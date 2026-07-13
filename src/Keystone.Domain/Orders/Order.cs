using Keystone.Domain.Common;
using Keystone.Domain.Orders.Events;
using Keystone.Domain.Shared;

namespace Keystone.Domain.Orders;

public sealed class Order : AggregateRoot
{
    private readonly List<OrderLine> _lines = [];

    public Guid CustomerId { get; private init; }
    public OrderStatus Status { get; private set; }
    public string Currency { get; private init; } = "NGN";
    public string? PaymentReference { get; private set; }
    public string? CancellationReason { get; private set; }
    public DateTimeOffset CreatedAt { get; private init; }
    public DateTimeOffset UpdatedAt { get; private set; }

    public IReadOnlyList<OrderLine> Lines => _lines.AsReadOnly();

    public Money Total => _lines.Aggregate(Money.Zero(Currency), (sum, line) => sum + line.LineTotal);

    private Order() { }

    public static Order Create(Guid customerId, string currency, IEnumerable<OrderLine> lines)
    {
        var lineList = lines.ToList();
        if (lineList.Count == 0)
            throw new ArgumentException("An order must have at least one line.", nameof(lines));

        var now = DateTimeOffset.UtcNow;
        var order = new Order
        {
            Id = Guid.NewGuid(),
            CustomerId = customerId,
            Currency = currency,
            Status = OrderStatus.Created,
            CreatedAt = now,
            UpdatedAt = now
        };
        order._lines.AddRange(lineList);

        order.Raise(new OrderCreated(order.Id, customerId, now));
        return order;
    }

    public void MarkAwaitingPayment()
    {
        EnsureStatus(OrderStatus.Created, nameof(MarkAwaitingPayment));
        Status = OrderStatus.AwaitingPayment;
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    public void Pay(string paymentReference)
    {
        if (string.IsNullOrWhiteSpace(paymentReference))
            throw new ArgumentException("Payment reference is required.", nameof(paymentReference));

        EnsureStatus(OrderStatus.AwaitingPayment, nameof(Pay));
        Status = OrderStatus.Paid;
        PaymentReference = paymentReference;
        UpdatedAt = DateTimeOffset.UtcNow;

        Raise(new OrderPaid(Id, paymentReference, UpdatedAt));
    }

    public void Fulfill()
    {
        EnsureStatus(OrderStatus.Paid, nameof(Fulfill));
        Status = OrderStatus.Fulfilled;
        UpdatedAt = DateTimeOffset.UtcNow;

        Raise(new OrderFulfilled(Id, UpdatedAt));
    }

    public void Cancel(string reason)
    {
        if (Status is not (OrderStatus.Created or OrderStatus.AwaitingPayment))
            throw new OrderStateException(Id, Status, nameof(Cancel));

        Status = OrderStatus.Cancelled;
        CancellationReason = reason;
        UpdatedAt = DateTimeOffset.UtcNow;

        Raise(new OrderCancelled(Id, reason, UpdatedAt));
    }

    private void EnsureStatus(OrderStatus required, string attemptedAction)
    {
        if (Status != required)
            throw new OrderStateException(Id, Status, attemptedAction);
    }
}
