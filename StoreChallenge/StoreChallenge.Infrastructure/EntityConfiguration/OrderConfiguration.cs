using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using StoreChallenge.Domain.Entities;

namespace StoreChallenge.Infrastructure.EntityConfiguration
{
    internal class OrderConfiguration : IEntityTypeConfiguration<Order>
    {
        public void Configure(EntityTypeBuilder<Order> builder)
        {
            builder.ToTable("Orders");
            builder.HasKey(w => w.Id);
            builder.HasIndex(w => w.Id).IsUnique();

            builder.Property(w => w.CustomerId).IsRequired();
            //builder.HasOne(w => w.Customer).WithMany().HasForeignKey(w => w.CustomerId);
            builder.HasOne(o => o.Customer).WithMany(c => c.Orders).HasForeignKey(o => o.CustomerId);

            builder.Property(w => w.OrderDate).IsRequired();
            builder.Property(w => w.TotalAmount).IsRequired().HasPrecision(10, 2);
            builder.Property(w => w.Status).HasMaxLength(25).IsRequired().HasConversion<string>();

            builder.HasMany(w => w.Itens).WithOne(w => w.Order).HasForeignKey(w => w.OrderId);
        }
    }
}