using BeautyManager.Domain.Common;
using BeautyManager.Domain.Exceptions;

namespace BeautyManager.Domain.Entities;

public class BusinessSettings : BaseEntity
{
    public string BusinessName { get; private set; } = null!;

    public string? PhoneNumber { get; private set; }
    public string? Email { get; private set; }
    public string? Address { get; private set; }

    public string TimeZoneId { get; private set; }
        = "Europe/Rome";

    public bool RemindersEnabled { get; private set; } = false;

    public int ReminderHoursBefore { get; private set; } = 24;

    public TimeOnly OpeningTime { get; private set; }
        = new(9, 0);

    public TimeOnly ClosingTime { get; private set; }
        = new(19, 0);

    public int CalendarSlotMinutes { get; private set; } = 15;

    protected BusinessSettings() { }

    public BusinessSettings(string businessName)
    {
        UpdateBusinessData(
            businessName,
            null,
            null,
            null);
    }

    public void UpdateBusinessData(
        string businessName,
        string? phoneNumber,
        string? email,
        string? address)
    {
        if (string.IsNullOrWhiteSpace(businessName))
            throw new DomainException(
                "Il nome dell'attività è obbligatorio.");

        BusinessName = businessName.Trim();
        PhoneNumber = phoneNumber?.Trim();
        Email = email?.Trim();
        Address = address?.Trim();

        MarkAsUpdated();
    }

    public void ConfigureReminders(
        bool enabled,
        int hoursBefore)
    {
        if (hoursBefore < 1 || hoursBefore > 168)
            throw new DomainException(
                "L'anticipo deve essere compreso tra 1 e 168 ore.");

        RemindersEnabled = enabled;
        ReminderHoursBefore = hoursBefore;

        MarkAsUpdated();
    }

    public void ConfigureCalendar(
        TimeOnly openingTime,
        TimeOnly closingTime,
        int slotMinutes)
    {
        if (closingTime <= openingTime)
            throw new DomainException(
                "Orario di chiusura non valido.");

        if (slotMinutes is not (5 or 10 or 15 or 20 or 30 or 60))
            throw new DomainException(
                "Intervallo del calendario non valido.");

        OpeningTime = openingTime;
        ClosingTime = closingTime;
        CalendarSlotMinutes = slotMinutes;

        MarkAsUpdated();
    }
}