using BeautyManager.Domain.Entities;
using BeautyManager.Domain.Exceptions;
using Xunit;

namespace BeautyManager.Tests.Domain;

public class BusinessSettingsTests
{
    [Fact]
    public void Constructor_ShouldSetDefaults()
    {
        var settings = new BusinessSettings("Beauty Center");

        Assert.Equal(24, settings.ReminderHoursBefore);
        Assert.False(settings.RemindersEnabled);
        Assert.Equal(15, settings.CalendarSlotMinutes);
    }

    [Fact]
    public void ConfigureReminders_ShouldUpdateSettings()
    {
        var settings = new BusinessSettings("Beauty Center");

        settings.ConfigureReminders(true, 48);

        Assert.True(settings.RemindersEnabled);
        Assert.Equal(48, settings.ReminderHoursBefore);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(169)]
    public void ConfigureReminders_ShouldRejectInvalidHours(
        int hours)
    {
        var settings = new BusinessSettings("Beauty Center");

        Assert.Throws<DomainException>(() =>
            settings.ConfigureReminders(true, hours));
    }

    [Fact]
    public void ConfigureCalendar_ShouldRejectInvalidHours()
    {
        var settings = new BusinessSettings("Beauty Center");

        Assert.Throws<DomainException>(() =>
            settings.ConfigureCalendar(
                new TimeOnly(19, 0),
                new TimeOnly(9, 0),
                15));
    }
}