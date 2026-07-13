namespace Keystone.Domain.Orders;

public enum OrderStatus
{
    Created,
    AwaitingPayment,
    Paid,
    Fulfilled,
    Cancelled,
    Refunded
}
