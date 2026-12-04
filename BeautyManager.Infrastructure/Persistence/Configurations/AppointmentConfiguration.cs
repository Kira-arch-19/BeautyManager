using BeautyManager.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BeautyManager.Infrastructure.Persistence.Configurations;

public class AppointmentConfiguration
    : IEntityTypeConfiguration<Appointment>
{
    public void Configure(
        EntityTypeBuilder<Appointment> builder)
    {
        builder.ToTable("Appointments", table =>
        {
            table.HasCheckConstraint(
                "CK_Appointments_Dates",
                "\"EndAt\" > \"StartAt\"");

            table.HasCheckConstraint(
                "CK_Appointments_Price",
                "\"Price\" >= 0");

            table.HasCheckConstraint(
                "CK_Appointments_Status",
                "\"Status\" BETWEEN 0 AND 4");

            table.HasCheckConstraint(
                "CK_Appointments_ScheduleVersion",
                "\"ScheduleVersion\" >= 1");
        });

        builder.HasKey(x => x.Id);

        builder.Property(x => x.StartAt)
            .HasColumnType("timestamp with time zone")
            .IsRequired();

        builder.Property(x => x.EndAt)
            .HasColumnType("timestamp with time zone")
            .IsRequired();

        builder.Property(x => x.Price)
            .HasPrecision(10, 2)
            .IsRequired();

        builder.Property(x => x.Notes)
            .HasMaxLength(4000);

        builder.Property(x => x.CancellationReason)
            .HasMaxLength(500);

        builder.Property(x => x.Status)
            .HasConversion<int>()
            .IsRequired();

        builder.Property(x => x.ScheduleVersion)
            .IsRequired();

        builder.Ignore(x => x.DurationMinutes);

        builder.HasOne(x => x.Customer)
            .WithMany()
            .HasForeignKey(x => x.CustomerId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Service)
            .WithMany()
            .HasForeignKey(x => x.ServiceId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => x.StartAt);

        builder.HasIndex(x => new
        {
            x.Status,
            x.StartAt
        });

        builder.HasIndex(x => new
        {
            x.CustomerId,
            x.StartAt
        });
    }
}