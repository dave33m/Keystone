using Keystone.Application.Common;
using Keystone.Application.Orders.DTOs;
using Keystone.Application.Orders.Interfaces;
using Keystone.Domain.Orders;
using Keystone.Domain.Shared;

namespace Keystone.Application.Orders.Services;

public sealed class OrderService(IOrderRepository orderRepository, IUnitOfWork unitOfWork) : IOrderService
{
    public async Task<OrderResponse> CreateOrderAsync(CreateOrderRequest request, CancellationToken cancellationToken = default)
    {
        var lines = request.Lines.Select(l =>
            new OrderLine(l.ProductId, l.ProductName, new Money(l.UnitPrice, request.Currency), l.Quantity));

        var order = Order.Create(request.CustomerId, request.Currency, lines);
        order.MarkAwaitingPayment();

        orderRepository.Add(order);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return ToResponse(order);
    }

    public async Task<OrderResponse?> GetOrderAsync(Guid orderId, CancellationToken cancellationToken = default)
    {
        var order = await orderRepository.GetByIdAsync(orderId, cancellationToken);
        return order is null ? null : ToResponse(order);
    }

    public async Task<OrderResponse> PayOrderAsync(Guid orderId, PayOrderRequest request, CancellationToken cancellationToken = default)
    {
        var order = await GetOrderOrThrowAsync(orderId, cancellationToken);

        order.Pay(request.PaymentReference);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return ToResponse(order);
    }

    public async Task<OrderResponse> FulfillOrderAsync(Guid orderId, CancellationToken cancellationToken = default)
    {
        var order = await GetOrderOrThrowAsync(orderId, cancellationToken);

        order.Fulfill();
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return ToResponse(order);
    }

    public async Task<OrderResponse> CancelOrderAsync(Guid orderId, string reason, CancellationToken cancellationToken = default)
    {
        var order = await GetOrderOrThrowAsync(orderId, cancellationToken);

        order.Cancel(reason);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return ToResponse(order);
    }

    private async Task<Order> GetOrderOrThrowAsync(Guid orderId, CancellationToken cancellationToken)
    {
        var order = await orderRepository.GetByIdAsync(orderId, cancellationToken);
        return order ?? throw new NotFoundException($"Order {orderId} was not found.");
    }

    private static OrderResponse ToResponse(Order order) => new(
        order.Id,
        order.CustomerId,
        order.Status.ToString(),
        order.Currency,
        order.Total.Amount,
        order.PaymentReference,
        order.Lines.Select(l => new OrderLineResponse(l.ProductId, l.ProductName, l.UnitPrice.Amount, l.Quantity, l.LineTotal.Amount)).ToList(),
        order.CreatedAt,
        order.UpdatedAt);
}
