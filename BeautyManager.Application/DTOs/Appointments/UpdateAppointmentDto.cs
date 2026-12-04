namespace BeautyManager.Application.DTOs.Appointments;

public sealed record UpdateAppointmentDto(
    DateTime LocalStartAt,
    string? Notes,
    bool ReminderEnabled,
    IReadOnlyList<SaveAppointmentServiceItemDto>? Services = null
);