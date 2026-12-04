using BeautyManager.Domain.Common;
using BeautyManager.Domain.Enums;
using BeautyManager.Domain.Exceptions;

namespace BeautyManager.Domain.Entities;

public class ReminderLog : BaseEntity
{
    public Guid AppointmentId { get; private set; }

    public int ScheduleVersion { get; private set; }

    public DateTime ScheduledAt { get; private set; }
    public DateTime? SentAt { get; private set; }
    public DateTime? DeliveredAt { get; private set; }

    public ReminderStatus Status { get; private set; }
        = ReminderStatus.Pending;

    public string? ProviderMessageId { get; private set; }
    public string? ErrorMessage { get; private set; }

    public int Attempts { get; private set; }

    public Appointment Appointment { get; private set; } = null!;

    protected ReminderLog() { }

    public ReminderLog(
        Guid appointmentId,
        DateTime scheduledAt,
        int scheduleVersion)
    {
        if (appointmentId == Guid.Empty)
            throw new DomainException(
                "Appuntamento non valido.");

        if (scheduledAt.Kind != DateTimeKind.Utc)
            throw new DomainException(
                "La data deve essere espressa in UTC.");

        if (scheduleVersion < 1)
            throw new DomainException(
                "Versione appuntamento non valida.");

        AppointmentId = appointmentId;
        ScheduledAt = scheduledAt;
        ScheduleVersion = scheduleVersion;
    }

    public void StartProcessing()
    {
        if (Status != ReminderStatus.Pending)
            throw new DomainException(
                "Il promemoria non è in attesa.");

        Status = ReminderStatus.Processing;
        Attempts++;

        MarkAsUpdated();
    }

    public void MarkAsSent(string providerMessageId)
    {
        if (Status != ReminderStatus.Processing)
            throw new DomainException(
                "Il promemoria non è in elaborazione.");

        if (string.IsNullOrWhiteSpace(providerMessageId))
            throw new DomainException(
                "Identificativo messaggio non valido.");

        ProviderMessageId = providerMessageId;
        SentAt = DateTime.UtcNow;

        Status = ReminderStatus.Sent;
        ErrorMessage = null;

        MarkAsUpdated();
    }

    public void MarkAsDelivered()
    {
        if (Status == ReminderStatus.Delivered)
            return;

        if (Status != ReminderStatus.Sent)
            throw new DomainException(
                "Il messaggio non risulta inviato.");

        Status = ReminderStatus.Delivered;
        DeliveredAt = DateTime.UtcNow;

        MarkAsUpdated();
    }

    public void MarkAsFailed(string error)
    {
        if (Status != ReminderStatus.Processing &&
            Status != ReminderStatus.Sent)
            throw new DomainException(
                "Stato del promemoria non valido.");

        Status = ReminderStatus.Failed;
        ErrorMessage = error;

        MarkAsUpdated();
    }

    public void ScheduleRetry(DateTime nextAttemptAt)
    {
        if (Status != ReminderStatus.Failed)
            throw new DomainException(
                "Il promemoria non può essere riprogrammato.");

        if (Attempts >= 3)
            throw new DomainException(
                "Numero massimo di tentativi raggiunto.");

        if (nextAttemptAt.Kind != DateTimeKind.Utc)
            throw new DomainException(
                "La data deve essere espressa in UTC.");

        ScheduledAt = nextAttemptAt;
        Status = ReminderStatus.Pending;

        MarkAsUpdated();
    }

    public void Cancel()
    {
        if (Status != ReminderStatus.Pending &&
            Status != ReminderStatus.Failed)
            throw new DomainException(
                "Il promemoria non può essere annullato.");

        Status = ReminderStatus.Cancelled;
        MarkAsUpdated();
    }
}