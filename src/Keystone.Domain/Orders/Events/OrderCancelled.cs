using Keystone.Domain.Common;

namespace Keystone.Domain.Orders.Events;

public sealed record OrderCancelled(Guid OrderId, string Reason, DateTimeOffset OccurredAt) : IDomainEvent;
