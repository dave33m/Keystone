using Keystone.Application.Orders.DTOs;

namespace Keystone.Application.Orders.Interfaces;

public interface IOrderService
{
    Task<OrderResponse> CreateOrderAsync(CreateOrderRequest request, CancellationToken cancellationToken = default);
    Task<OrderResponse?> GetOrderAsync(Guid orderId, CancellationToken cancellationToken = default);
    Task<OrderResponse> PayOrderAsync(Guid orderId, PayOrderRequest request, CancellationToken cancellationToken = default);
    Task<OrderResponse> FulfillOrderAsync(Guid orderId, CancellationToken cancellationToken = default);
    Task<OrderResponse> CancelOrderAsync(Guid orderId, string reason, CancellationToken cancellationToken = default);
}
