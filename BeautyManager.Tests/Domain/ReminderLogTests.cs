using BeautyManager.Domain.Entities;
using BeautyManager.Domain.Enums;
using BeautyManager.Domain.Exceptions;
using Xunit;

namespace BeautyManager.Tests.Domain;

public class ReminderLogTests
{
    private static ReminderLog CreateReminder()
    {
        return new ReminderLog(
            Guid.NewGuid(),
            DateTime.UtcNow.AddHours(1),
            1);
    }

    [Fact]
    public void Constructor_ShouldCreatePendingReminder()
    {
        var reminder = CreateReminder();

        Assert.Equal(ReminderStatus.Pending, reminder.Status);
        Assert.Equal(0, reminder.Attempts);
    }

    [Fact]
    public void StartProcessing_ShouldIncreaseAttempts()
    {
        var reminder = CreateReminder();

        reminder.StartProcessing();

        Assert.Equal(ReminderStatus.Processing, reminder.Status);
        Assert.Equal(1, reminder.Attempts);
    }

    [Fact]
    public void MarkAsSent_ShouldSaveMessageId()
    {
        var reminder = CreateReminder();

        reminder.StartProcessing();
        reminder.MarkAsSent("wamid.example");

        Assert.Equal(ReminderStatus.Sent, reminder.Status);
        Assert.Equal("wamid.example", reminder.ProviderMessageId);
        Assert.NotNull(reminder.SentAt);
    }

    [Fact]
    public void FailedReminder_ShouldAllowRetry()
    {
        var reminder = CreateReminder();

        reminder.StartProcessing();
        reminder.MarkAsFailed("Errore temporaneo");
        reminder.ScheduleRetry(DateTime.UtcNow.AddMinutes(5));

        Assert.Equal(ReminderStatus.Pending, reminder.Status);
        Assert.Equal(1, reminder.Attempts);
    }

    [Fact]
    public void Retry_ShouldRejectMoreThanThreeAttempts()
    {
        var reminder = CreateReminder();

        for (int i = 0; i < 3; i++)
        {
            reminder.StartProcessing();
            reminder.MarkAsFailed("Errore");

            if (i < 2)
                reminder.ScheduleRetry(
                    DateTime.UtcNow.AddMinutes(5));
        }

        Assert.Throws<DomainException>(() =>
            reminder.ScheduleRetry(
                DateTime.UtcNow.AddMinutes(5)));
    }
}