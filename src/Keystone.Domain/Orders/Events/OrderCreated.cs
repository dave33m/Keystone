using Keystone.Domain.Common;

namespace Keystone.Domain.Orders.Events;

public sealed record OrderCreated(Guid OrderId, Guid CustomerId, DateTimeOffset OccurredAt) : IDomainEvent;
