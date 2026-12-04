namespace BeautyManager.Application.DTOs.Appointments;

public sealed record CreateAppointmentDto(
    Guid CustomerId,
    Guid ServiceId,
    DateTime LocalStartAt,
    decimal? Price,
    string? Notes,
    bool ReminderEnabled,
    IReadOnlyList<SaveAppointmentServiceItemDto>? Services = null
);