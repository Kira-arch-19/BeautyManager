using BeautyManager.Domain.Common;
using BeautyManager.Domain.Enums;
using BeautyManager.Domain.Exceptions;

namespace BeautyManager.Domain.Entities;

public class Appointment : BaseEntity
{
    public Guid CustomerId { get; private set; }
    public Guid ServiceId { get; private set; }

    public DateTime StartAt { get; private set; }
    public DateTime EndAt { get; private set; }

    public decimal Price { get; private set; }
    public string? Notes { get; private set; }

    public AppointmentStatus Status { get; private set; }
        = AppointmentStatus.Scheduled;

    public bool ReminderEnabled { get; private set; } = true;

    public int ScheduleVersion { get; private set; } = 1;

    public string? CancellationReason { get; private set; }

     public Customer Customer { get; private set; } = null!;

    public Service Service { get; private set; } = null!;
 
    private readonly List<AppointmentServiceItem> _serviceItems
    = new();

    public IReadOnlyCollection<AppointmentServiceItem> ServiceItems
    => _serviceItems.AsReadOnly();

    public int DurationMinutes =>
        (int)(EndAt - StartAt).TotalMinutes;

    protected Appointment() { }

    public Appointment(
        Guid customerId,
        Guid serviceId,
        DateTime startAt,
        DateTime endAt,
        decimal price,
        string? notes = null,
        bool reminderEnabled = true)
    {
        if (customerId == Guid.Empty)
            throw new DomainException("Cliente non valido.");

        if (serviceId == Guid.Empty)
            throw new DomainException("Trattamento non valido.");

        ValidateDates(startAt, endAt);

        if (price < 0)
            throw new DomainException("Prezzo non valido.");

        CustomerId = customerId;
        ServiceId = serviceId;
        StartAt = startAt;
        EndAt = endAt;
        Price = price;
        Notes = notes?.Trim();
        ReminderEnabled = reminderEnabled;
    }

    public void Reschedule(
        DateTime startAt,
        DateTime endAt)
    {
        EnsureEditable();
        ValidateDates(startAt, endAt);

        if (StartAt == startAt && EndAt == endAt)
            return;

        StartAt = startAt;
        EndAt = endAt;

        ScheduleVersion++;
        Status = AppointmentStatus.Scheduled;

        MarkAsUpdated();
    }

    public void Confirm()
    {
        if (Status != AppointmentStatus.Scheduled)
            throw new DomainException(
                "L'appuntamento non può essere confermato.");

        Status = AppointmentStatus.Confirmed;
        MarkAsUpdated();
    }

    public void Complete()
    {
        EnsureEditable();

        if (DateTime.UtcNow < StartAt)
            throw new DomainException(
                "L'appuntamento non è ancora iniziato.");

        Status = AppointmentStatus.Completed;
        MarkAsUpdated();
    }

    public void Cancel(string? reason = null)
    {
        EnsureEditable();

        Status = AppointmentStatus.Cancelled;
        CancellationReason = reason?.Trim();

        MarkAsUpdated();
    }

    public void MarkAsNoShow()
    {
        EnsureEditable();

        if (DateTime.UtcNow < StartAt)
            throw new DomainException(
                "L'appuntamento non è ancora iniziato.");

        Status = AppointmentStatus.NoShow;
        MarkAsUpdated();
    }

    public void UpdatePrice(decimal price)
    {
        EnsureEditable();

        if (price < 0)
            throw new DomainException("Prezzo non valido.");

        Price = price;
        MarkAsUpdated();
    }

    public void UpdateNotes(string? notes)
    {
        Notes = notes?.Trim();
        MarkAsUpdated();
    }

    public void SetReminderEnabled(bool enabled)
    {
        EnsureEditable();

        ReminderEnabled = enabled;
        MarkAsUpdated();
    }

    public bool Overlaps(
        DateTime startAt,
        DateTime endAt)
    {
        return StartAt < endAt && EndAt > startAt;
    }

    private void EnsureEditable()
    {
        if (Status != AppointmentStatus.Scheduled &&
            Status != AppointmentStatus.Confirmed)
        {
            throw new DomainException(
                "L'appuntamento non è più modificabile.");
        }
    }

    private static void ValidateDates(
        DateTime startAt,
        DateTime endAt)
    {
        if (startAt.Kind != DateTimeKind.Utc ||
            endAt.Kind != DateTimeKind.Utc)
            throw new DomainException(
                "Gli orari devono essere espressi in UTC.");

        if (endAt <= startAt)
            throw new DomainException(
                "L'orario di fine deve essere successivo all'inizio.");
    }
}