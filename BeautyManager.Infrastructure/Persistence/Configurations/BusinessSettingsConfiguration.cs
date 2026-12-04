using BeautyManager.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BeautyManager.Infrastructure.Persistence.Configurations;

public class BusinessSettingsConfiguration
    : IEntityTypeConfiguration<BusinessSettings>
{
    public void Configure(
        EntityTypeBuilder<BusinessSettings> builder)
    {
        builder.ToTable("BusinessSettings", table =>
        {
            table.HasCheckConstraint(
                "CK_BusinessSettings_ReminderHours",
                "\"ReminderHoursBefore\" BETWEEN 1 AND 168");

            table.HasCheckConstraint(
                "CK_BusinessSettings_OpeningHours",
                "\"ClosingTime\" > \"OpeningTime\"");

            table.HasCheckConstraint(
                "CK_BusinessSettings_SlotMinutes",
                "\"CalendarSlotMinutes\" IN (5,10,15,20,30,60)");
        });

        builder.HasKey(x => x.Id);

        builder.Property(x => x.BusinessName)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(x => x.PhoneNumber)
            .HasMaxLength(30);

        builder.Property(x => x.Email)
            .HasMaxLength(254);

        builder.Property(x => x.Address)
            .HasMaxLength(300);

        builder.Property(x => x.TimeZoneId)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(x => x.OpeningTime)
            .HasColumnType("time without time zone");

        builder.Property(x => x.ClosingTime)
            .HasColumnType("time without time zone");

        builder.Property<int>("SingletonKey")
            .HasDefaultValue(1);

        builder.HasIndex("SingletonKey")
            .IsUnique();

        builder.ToTable("BusinessSettings", table =>
        {
            table.HasCheckConstraint(
                "CK_BusinessSettings_Singleton",
                "\"SingletonKey\" = 1");
        });
    }
}