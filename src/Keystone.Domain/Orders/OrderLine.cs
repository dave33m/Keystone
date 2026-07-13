using Keystone.Domain.Shared;

namespace Keystone.Domain.Orders;

public sealed class OrderLine
{
    public Guid Id { get; private init; }
    public Guid ProductId { get; private init; }
    public string ProductName { get; private init; } = string.Empty;
    public Money UnitPrice { get; private init; }
    public int Quantity { get; private init; }

    public Money LineTotal => UnitPrice * Quantity;

    private OrderLine() { }

    public OrderLine(Guid productId, string productName, Money unitPrice, int quantity)
    {
        if (string.IsNullOrWhiteSpace(productName))
            throw new ArgumentException("Product name is required.", nameof(productName));
        if (quantity <= 0)
            throw new ArgumentOutOfRangeException(nameof(quantity), "Quantity must be greater than zero.");

        Id = Guid.NewGuid();
        ProductId = productId;
        ProductName = productName;
        UnitPrice = unitPrice;
        Quantity = quantity;
    }
}
