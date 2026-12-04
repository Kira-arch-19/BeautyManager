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

        return new Appointment(
            Guid.NewGuid(),
            Guid.NewGuid(),
            start,
            start.AddMinutes(60),
            35m);
    }

    [Fact]
    public void Constructor_ShouldCreateAppointment()
    {
        var appointment = CreateAppointment();

        Assert.Equal(
            AppointmentStatus.Scheduled,
            appointment.Status);

        Assert.Equal(60, appointment.DurationMinutes);
        Assert.True(appointment.ReminderEnabled);
    }

    [Fact]
    public void Constructor_ShouldRejectInvalidDates()
    {
        var start = DateTime.UtcNow.AddDays(1);

        Assert.Throws<DomainException>(() =>
            new Appointment(
                Guid.NewGuid(),
                Guid.NewGuid(),
                start,
                start.AddMinutes(-30),
                35m));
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

        appointment.Reschedule(
            start,
            start.AddHours(1));

        Assert.Equal(2, appointment.ScheduleVersion);
        Assert.Equal(start, appointment.StartAt);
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
}