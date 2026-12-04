namespace BeautyManager.Application.DTOs.Appointments;

public sealed record AppointmentOptionsDto(
    IReadOnlyList<CustomerOptionDto> Customers,
    IReadOnlyList<ServiceOptionDto> Services,
    string TimeZoneId,
    TimeOnly OpeningTime,
    TimeOnly ClosingTime,
    int CalendarSlotMinutes,
    bool RemindersEnabled,
    int ReminderHoursBefore);