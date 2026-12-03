using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using VCMessaging.Domain.Entities;

namespace VCMessaging.Infrastructure.Persistence.Configurations;

public class CustomerConfiguration : IEntityTypeConfiguration<Customer>
{
    public void Configure(EntityTypeBuilder<Customer> builder)
    {
        builder.Property(c => c.CreditNumber).HasMaxLength(50);
        builder.HasIndex(c => c.CreditNumber).IsUnique();

        builder.Property(c => c.Name).HasMaxLength(200);
        builder.Property(c => c.PhoneNumber).HasMaxLength(20);
        builder.Property(c => c.Amount).HasPrecision(18, 2);
    }
}