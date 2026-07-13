using Keystone.Application.Common;
using Keystone.Domain.Common;
using Keystone.Domain.Orders;
using Microsoft.EntityFrameworkCore;

namespace Keystone.Infrastructure.Persistence;

public sealed class KeystoneDbContext(DbContextOptions<KeystoneDbContext> options) : DbContext(options), IUnitOfWork
{
    public DbSet<Order> Orders => Set<Order>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(KeystoneDbContext).Assembly);
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        foreach (var entry in ChangeTracker.Entries<AggregateRoot>())
        {
            if (entry.State is EntityState.Modified or EntityState.Added)
                entry.Entity.IncrementVersion();
        }

        return base.SaveChangesAsync(cancellationToken);
    }

    async Task IUnitOfWork.SaveChangesAsync(CancellationToken cancellationToken) =>
        await SaveChangesAsync(cancellationToken);
}
