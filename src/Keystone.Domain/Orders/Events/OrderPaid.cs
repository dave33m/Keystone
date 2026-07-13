using Keystone.Domain.Common;

namespace Keystone.Domain.Orders.Events;

public sealed record OrderPaid(Guid OrderId, string PaymentReference, DateTimeOffset OccurredAt) : IDomainEvent;
