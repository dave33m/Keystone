namespace Keystone.Application.Orders.DTOs;

public sealed record OrderLineRequest(Guid ProductId, string ProductName, decimal UnitPrice, int Quantity);
