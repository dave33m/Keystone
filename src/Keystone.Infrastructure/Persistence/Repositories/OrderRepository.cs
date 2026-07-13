using Keystone.Application.Orders.Interfaces;
using Keystone.Domain.Orders;
using Microsoft.EntityFrameworkCore;

namespace Keystone.Infrastructure.Persistence.Repositories;

public sealed class OrderRepository(KeystoneDbContext dbContext) : IOrderRepository
{
    public Task<Order?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        dbContext.Orders.FirstOrDefaultAsync(o => o.Id == id, cancellationToken);

    public void Add(Order order) => dbContext.Orders.Add(order);
}
