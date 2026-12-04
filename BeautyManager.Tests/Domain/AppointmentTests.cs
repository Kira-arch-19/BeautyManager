using BeautyManager.Domain.Entities;
using BeautyManager.Domain.Enums;
using BeautyManager.Domain.Exceptions;
using Xunit;

namespace BeautyManager.Tests.Domain;

public class AppointmentTests
{
    private static Appointment CreateAppointment()
    {
        var start = DateTime.UtcNow.AddDays(1);

        var services = new List<AppointmentServiceSelection>
        {
            new(
                Guid.NewGuid(),
                "Massaggio",
                "#D8B4C8",
                60,
                35m)
        };

        return new Appointment(
            Guid.NewGuid(),
            start,
            services);
    }

    [Fact]
    public void Constructor_ShouldCreateAppointment()
    {
        var appointment = CreateAppointment();

        Assert.Equal(
            AppointmentStatus.Scheduled,
            appointment.Status);

        Assert.Equal(60, appointment.DurationMinutes);
        Assert.Equal(35m, appointment.Price);
        Assert.True(appointment.ReminderEnabled);
        Assert.Single(appointment.ServiceItems);
    }

    [Fact]
    public void Constructor_ShouldRejectInvalidDuration()
    {
        var start = DateTime.UtcNow.AddDays(1);

        var services = new List<AppointmentServiceSelection>
        {
            new(
                Guid.NewGuid(),
                "Massaggio",
                "#D8B4C8",
                -30,
                35m)
        };

        Assert.Throws<DomainException>(() =>
            new Appointment(
                Guid.NewGuid(),
                start,
                services));
    }

    [Fact]
    public void Confirm_ShouldChangeStatus()
    {
        var appointment = CreateAppointment();

        appointment.Confirm();

        Assert.Equal(
            AppointmentStatus.Confirmed,
            appointment.Status);
    }

    [Fact]
    public void Cancel_ShouldChangeStatus()
    {
        var appointment = CreateAppointment();

        appointment.Cancel("Richiesta del cliente");

        Assert.Equal(
            AppointmentStatus.Cancelled,
            appointment.Status);

        Assert.Equal(
            "Richiesta del cliente",
            appointment.CancellationReason);
    }

    [Fact]
    public void Reschedule_ShouldIncreaseVersion()
    {
        var appointment = CreateAppointment();

        var start = DateTime.UtcNow.AddDays(3);

        var previousVersion = appointment.ScheduleVersion;

        appointment.Reschedule(
            start,
            start.AddHours(1));

        Assert.Equal(
            previousVersion + 1,
            appointment.ScheduleVersion);

        Assert.Equal(start, appointment.StartAt);
        Assert.Equal(start.AddHours(1), appointment.EndAt);
        Assert.Equal(60, appointment.DurationMinutes);
        Assert.Equal(35m, appointment.Price);
    }

    [Fact]
    public void CancelledAppointment_ShouldNotBeRescheduled()
    {
        var appointment = CreateAppointment();

        appointment.Cancel();

        var start = DateTime.UtcNow.AddDays(3);

        Assert.Throws<DomainException>(() =>
            appointment.Reschedule(
                start,
                start.AddHours(1)));
    }

    [Fact]
    public void Overlaps_ShouldDetectConflict()
    {
        var appointment = CreateAppointment();

        Assert.True(appointment.Overlaps(
            appointment.StartAt.AddMinutes(15),
            appointment.EndAt.AddMinutes(15)));
    }

    [Fact]
    public void Overlaps_ShouldAllowAdjacentAppointments()
    {
        var appointment = CreateAppointment();

        Assert.False(appointment.Overlaps(
            appointment.EndAt,
            appointment.EndAt.AddHours(1)));
    }

    [Fact]
    public void Constructor_ShouldRejectNonUtcStart()
    {
        var start = DateTime.SpecifyKind(
            DateTime.Today.AddHours(10),
            DateTimeKind.Unspecified);

        var services = new List<AppointmentServiceSelection>
        {
            new(
                Guid.NewGuid(),
                "Massaggio",
                "#D8B4C8",
                60,
                35m)
        };

        Assert.Throws<DomainException>(() =>
            new Appointment(
                Guid.NewGuid(),
                start,
                services));
    }

    [Fact]
    public void Constructor_ShouldAllowPastAppointments()
    {
        var start = DateTime.UtcNow.AddDays(-5);

        var services = new List<AppointmentServiceSelection>
        {
            new(
                Guid.NewGuid(),
                "Manicure",
                "#D8B4C8",
                30,
                25m)
        };

        var appointment = new Appointment(
            Guid.NewGuid(),
            start,
            services,
            reminderEnabled: false);

        Assert.Equal(start, appointment.StartAt);
        Assert.Equal(30, appointment.DurationMinutes);
        Assert.False(appointment.ReminderEnabled);
    }

    [Fact]
    public void Reschedule_ShouldPreserveServiceItems()
    {
        var appointment = CreateAppointment();

        var originalItem = appointment.ServiceItems.Single();

        var start = DateTime.UtcNow.AddDays(5);

        appointment.Reschedule(
            start,
            start.AddMinutes(60));

        var updatedItem = appointment.ServiceItems.Single();

        Assert.Equal(originalItem.Id, updatedItem.Id);
        Assert.Equal(originalItem.ServiceId, updatedItem.ServiceId);
        Assert.Equal(35m, updatedItem.Price);
        Assert.Equal(60, updatedItem.DurationMinutes);
    }
}