using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using StoreChallenge.Domain.Entities;

namespace StoreChallenge.Infrastructure.EntityConfiguration
{
    internal class CustomerConfiguration : IEntityTypeConfiguration<Customer>
    {
        public void Configure(EntityTypeBuilder<Customer> builder)
        {
            builder.ToTable("Customers");
            builder.HasKey(w => w.Id);
            builder.HasIndex(w => w.Id).IsUnique();

            builder.Property(w => w.Name).HasMaxLength(150).IsRequired();
            builder.Property(w => w.Email).HasMaxLength(150).IsRequired();
            builder.Property(w => w.Phone).HasMaxLength(25).IsRequired();
        }
    }
}