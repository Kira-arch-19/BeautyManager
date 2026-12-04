using BeautyManager.Domain.Enums;

namespace BeautyManager.Application.DTOs.Appointments;

public sealed record AppointmentDto(
    Guid Id,
    Guid CustomerId,
    string CustomerName,
    string CustomerPhone,
    bool CustomerWhatsAppOptIn,
    Guid ServiceId,
    string ServiceName,
    string ServiceColor,
    DateTime StartAt,
    DateTime EndAt,
    decimal Price,
    string? Notes,
    AppointmentStatus Status,
    bool ReminderEnabled,
    int ScheduleVersion,
    string? CancellationReason,
    DateTime CreatedAt,
    DateTime? UpdatedAt)
{
    public int DurationMinutes =>
        (int)(EndAt - StartAt).TotalMinutes;

    public bool IsEditable =>
        Status == AppointmentStatus.Scheduled ||
        Status == AppointmentStatus.Confirmed;

    public string WhatsAppUrl =>
        $"https://wa.me/{CustomerPhone.TrimStart('+')}";
    
    public IReadOnlyList<AppointmentServiceItemDto> ServiceItems
    { get; init; }
    = Array.Empty<AppointmentServiceItemDto>();
}