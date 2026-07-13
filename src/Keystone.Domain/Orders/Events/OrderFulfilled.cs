using Keystone.Domain.Common;

namespace Keystone.Domain.Orders.Events;

public sealed record OrderFulfilled(Guid OrderId, DateTimeOffset OccurredAt) : IDomainEvent;
