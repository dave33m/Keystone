using Keystone.Domain.Orders;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Keystone.Infrastructure.Persistence.Configurations;

public sealed class OrderLineConfiguration : IEntityTypeConfiguration<OrderLine>
{
    public void Configure(EntityTypeBuilder<OrderLine> builder)
    {
        builder.ToTable("OrderLines");
        builder.HasKey(l => l.Id);

        builder.Property(l => l.ProductId).IsRequired();
        builder.Property(l => l.ProductName).HasMaxLength(256).IsRequired();
        builder.Property(l => l.Quantity).IsRequired();
        builder.Ignore(l => l.LineTotal);

        builder.ComplexProperty(l => l.UnitPrice, price =>
        {
            price.Property(p => p.Amount).HasColumnName("UnitPriceAmount").HasPrecision(18, 2);
            price.Property(p => p.Currency).HasColumnName("UnitPriceCurrency").HasMaxLength(3);
        });
    }
}
