using BeautyManager.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BeautyManager.Infrastructure.Persistence.Configurations;

public class CustomerConfiguration
    : IEntityTypeConfiguration<Customer>
{
    public void Configure(EntityTypeBuilder<Customer> builder)
    {
        builder.ToTable("Customers");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.FirstName)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(x => x.LastName)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(x => x.PhoneNumber)
            .IsRequired()
            .HasMaxLength(16);

        builder.Property(x => x.Email)
            .HasMaxLength(254);

        builder.Property(x => x.Notes)
            .HasMaxLength(4000);

        builder.Property(x => x.IsActive)
            .IsRequired();

        builder.Property(x => x.WhatsAppOptIn)
            .IsRequired();

        builder.Ignore(x => x.FullName);

        builder.HasIndex(x => x.PhoneNumber);

        builder.HasIndex(x => new
        {
            x.LastName,
            x.FirstName
        });

        builder.HasIndex(x => x.IsActive);
    }
}