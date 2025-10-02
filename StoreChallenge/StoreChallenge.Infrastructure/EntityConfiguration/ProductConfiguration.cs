using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using StoreChallenge.Domain.Entities;

namespace StoreChallenge.Infrastructure.EntityConfiguration
{
    internal class ProductConfiguration : IEntityTypeConfiguration<Product>
    {
        public void Configure(EntityTypeBuilder<Product> builder)
        {
            builder.ToTable("Products");
            builder.HasKey(w => w.Id);
            builder.HasIndex(w => w.Id).IsUnique();

            builder.Property(w => w.Name).HasMaxLength(150).IsRequired();
            builder.Property(w => w.Price).IsRequired().HasPrecision(10, 2);

            builder.HasData(
                new Product(){ Id = 1, Name = "Bolinha de gude", Price = 5 },
                new Product(){ Id = 2, Name = "Furapé", Price = 3 },
                new Product(){ Id = 3, Name = "Patinete", Price = 45 }
            );
        }
    }
}
