        using BeautyManager.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BeautyManager.Infrastructure.Persistence.Configurations;

public class ReminderLogConfiguration
    : IEntityTypeConfiguration<ReminderLog>
{
    public void Configure(
        EntityTypeBuilder<ReminderLog> builder)
    {
        builder.ToTable("ReminderLogs", table =>
        {
            table.HasCheckConstraint(
                "CK_ReminderLogs_Attempts",
                "\"Attempts\" BETWEEN 0 AND 3");

            table.HasCheckConstraint(
                "CK_ReminderLogs_Status",
                "\"Status\" BETWEEN 0 AND 5");

            table.HasCheckConstraint(
                "CK_ReminderLogs_ScheduleVersion",
                "\"ScheduleVersion\" >= 1");
        });

        builder.HasKey(x => x.Id);

        builder.Property(x => x.ScheduledAt)
            .HasColumnType("timestamp with time zone")
            .IsRequired();

        builder.Property(x => x.Status)
            .HasConversion<int>()
            .IsRequired();

        builder.Property(x => x.ProviderMessageId)
            .HasMaxLength(255);

        builder.Property(x => x.ErrorMessage)
            .HasMaxLength(4000);

        builder.HasOne(x => x.Appointment)
            .WithMany()
            .HasForeignKey(x => x.AppointmentId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => new
        {
            x.AppointmentId,
            x.ScheduleVersion
        })
        .IsUnique();

        builder.HasIndex(x => new
        {
            x.Status,
            x.ScheduledAt
        });

        builder.HasIndex(x => x.ProviderMessageId)
            .IsUnique();
    }
}