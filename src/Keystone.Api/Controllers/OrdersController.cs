using Keystone.Application.Orders.DTOs;
using Keystone.Application.Orders.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Keystone.Api.Controllers;

[ApiController]
[Route("api/v1/orders")]
public sealed class OrdersController(IOrderService orderService) : ControllerBase
{
    [HttpPost]
    public async Task<ActionResult<OrderResponse>> Create(CreateOrderRequest request, CancellationToken cancellationToken)
    {
        var order = await orderService.CreateOrderAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { orderId = order.Id }, order);
    }

    [HttpGet("{orderId:guid}")]
    public async Task<ActionResult<OrderResponse>> GetById(Guid orderId, CancellationToken cancellationToken)
    {
        var order = await orderService.GetOrderAsync(orderId, cancellationToken);
        return order is null ? NotFound() : Ok(order);
    }

    [HttpPost("{orderId:guid}/pay")]
    public async Task<ActionResult<OrderResponse>> Pay(Guid orderId, PayOrderRequest request, CancellationToken cancellationToken)
    {
        var order = await orderService.PayOrderAsync(orderId, request, cancellationToken);
        return Ok(order);
    }

    [HttpPost("{orderId:guid}/fulfill")]
    public async Task<ActionResult<OrderResponse>> Fulfill(Guid orderId, CancellationToken cancellationToken)
    {
        var order = await orderService.FulfillOrderAsync(orderId, cancellationToken);
        return Ok(order);
    }

    [HttpPost("{orderId:guid}/cancel")]
    public async Task<ActionResult<OrderResponse>> Cancel(Guid orderId, [FromBody] string reason, CancellationToken cancellationToken)
    {
        var order = await orderService.CancelOrderAsync(orderId, reason, cancellationToken);
        return Ok(order);
    }
}
