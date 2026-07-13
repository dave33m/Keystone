namespace Keystone.Application.Orders.DTOs;

public sealed record CreateOrderRequest(Guid CustomerId, string Currency, IReadOnlyList<OrderLineRequest> Lines);
