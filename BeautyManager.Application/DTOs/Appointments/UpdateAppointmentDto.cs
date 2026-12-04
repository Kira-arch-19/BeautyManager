namespace BeautyManager.Application.DTOs.Appointments;

public sealed record UpdateAppointmentDto(
    DateTime LocalStartAt,
    decimal Price,
    string? Notes,
    bool ReminderEnabled,
    IReadOnlyList<SaveAppointmentServiceItemDto>? Services = null
);