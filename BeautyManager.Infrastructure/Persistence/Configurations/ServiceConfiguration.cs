using BeautyManager.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BeautyManager.Infrastructure.Persistence.Configurations;

public class ServiceConfiguration
    : IEntityTypeConfiguration<Service>
{
    public void Configure(EntityTypeBuilder<Service> builder)
    {
        builder.ToTable("Services", table =>
        {
            table.HasCheckConstraint(
                "CK_Services_Price",
                "\"Price\" >= 0");

            table.HasCheckConstraint(
                "CK_Services_Duration",
                "\"DurationMinutes\" BETWEEN 1 AND 1440");
        });

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Name)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(x => x.Description)
            .HasMaxLength(2000);

        builder.Property(x => x.DurationMinutes)
            .IsRequired();

        builder.Property(x => x.Price)
            .HasPrecision(10, 2)
            .IsRequired();

        builder.Property(x => x.Color)
            .IsRequired()
            .HasMaxLength(7);

        builder.HasIndex(x => x.Name);

        builder.HasIndex(x => x.IsActive);
    }
}