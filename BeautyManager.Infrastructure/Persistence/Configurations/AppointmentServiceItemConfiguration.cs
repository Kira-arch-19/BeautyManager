using BeautyManager.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BeautyManager.Infrastructure.Persistence.Configurations;

public class AppointmentServiceItemConfiguration
    : IEntityTypeConfiguration<AppointmentServiceItem>
{
    public void Configure(
        EntityTypeBuilder<AppointmentServiceItem> builder)
    {
        builder.ToTable("AppointmentServiceItems", table =>
        {
            table.HasCheckConstraint(
                "CK_AppointmentServiceItems_Price",
                "\"Price\" >= 0");

            table.HasCheckConstraint(
                "CK_AppointmentServiceItems_Duration",
                "\"DurationMinutes\" BETWEEN 1 AND 1440");

            table.HasCheckConstraint(
                "CK_AppointmentServiceItems_SortOrder",
                "\"SortOrder\" >= 0");
        });

        builder.HasKey(x => x.Id);

        builder.Property(x => x.ServiceName)
            .HasMaxLength(150)
            .IsRequired();

        builder.Property(x => x.ServiceColor)
            .HasMaxLength(7)
            .IsRequired();

        builder.Property(x => x.Price)
            .HasPrecision(10, 2)
            .IsRequired();

        builder.HasOne(x => x.Appointment)
            .WithMany(x => x.ServiceItems)
            .HasForeignKey(x => x.AppointmentId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(x => x.Service)
            .WithMany()
            .HasForeignKey(x => x.ServiceId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => x.ServiceId);

        builder.HasIndex(x => new
        {
            x.AppointmentId,
            x.SortOrder
        });
    }
}