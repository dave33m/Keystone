using Keystone.Domain.Common;

namespace Keystone.Domain.Orders;

public sealed class OrderStateException(Guid orderId, OrderStatus currentStatus, string attemptedAction)
    : DomainException($"Order {orderId} cannot {attemptedAction} while in status {currentStatus}.");
