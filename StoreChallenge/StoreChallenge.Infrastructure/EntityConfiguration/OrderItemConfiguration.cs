using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using StoreChallenge.Domain.Entities;

namespace StoreChallenge.Infrastructure.EntityConfiguration
{
    internal class OrderItemConfiguration : IEntityTypeConfiguration<OrderItem>
    {
        public void Configure(EntityTypeBuilder<OrderItem> builder)
        {
            builder.ToTable("OrderItens");
            builder.HasKey(w => w.Id);
            builder.HasIndex(w => w.Id).IsUnique();

            builder.Property(w => w.OrderId).IsRequired();
            //builder.HasOne(w => w.Order).WithMany().HasForeignKey(w => w.OrderId);
            builder.HasOne(oi => oi.Order).WithMany(o => o.Itens).HasForeignKey(oi => oi.OrderId);

            builder.Property(w => w.ProductId).IsRequired();
            //builder.HasOne(w => w.Product).WithMany().HasForeignKey(w => w.ProductId);
            builder.HasOne(oi => oi.Product).WithMany(p => p.OrderItems).HasForeignKey(oi => oi.ProductId);

            builder.Property(w => w.ProductName).HasMaxLength(150).IsRequired();
            builder.Property(w => w.Quantity).IsRequired();
            builder.Property(w => w.UnitPrice).IsRequired().HasPrecision(10, 2);
            builder.Property(w => w.TotalPrice).IsRequired().HasPrecision(10, 2);
        }
    }
}