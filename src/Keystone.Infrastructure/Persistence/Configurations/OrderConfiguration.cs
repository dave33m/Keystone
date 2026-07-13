using Keystone.Domain.Orders;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Keystone.Infrastructure.Persistence.Configurations;

public sealed class OrderConfiguration : IEntityTypeConfiguration<Order>
{
    public void Configure(EntityTypeBuilder<Order> builder)
    {
        builder.ToTable("Orders");
        builder.HasKey(o => o.Id);

        builder.Property(o => o.CustomerId).IsRequired();
        builder.Property(o => o.Currency).HasMaxLength(3).IsRequired();
        builder.Property(o => o.Status).HasConversion<string>().HasMaxLength(32).IsRequired();
        builder.Property(o => o.PaymentReference).HasMaxLength(128);
        builder.Property(o => o.CancellationReason).HasMaxLength(256);
        builder.Property(o => o.CreatedAt).IsRequired();
        builder.Property(o => o.UpdatedAt).IsRequired();
        builder.Property(o => o.Version).IsConcurrencyToken();

        builder.Ignore(o => o.DomainEvents);
        builder.Ignore(o => o.Total);

        // OrderLine is mapped as its own entity (see OrderLineConfiguration) rather than an EF "owned"
        // type: Money is a struct, and EF Core 9's owned-navigation builder doesn't support nesting a
        // complex type (Money) inside an owned collection (OwnsOne requires a reference type). The
        // aggregate boundary is still enforced at the application layer -- OrderLine has no repository
        // of its own and is only ever reached through Order.
        builder.HasMany(o => o.Lines)
            .WithOne()
            .HasForeignKey("OrderId")
            .IsRequired()
            .OnDelete(DeleteBehavior.Cascade);

        builder.Navigation(o => o.Lines).UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}
