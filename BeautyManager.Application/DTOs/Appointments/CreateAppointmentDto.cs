namespace BeautyManager.Application.DTOs.Appointments;

public sealed record CreateAppointmentDto(
    Guid CustomerId,
    DateTime LocalStartAt,
    IReadOnlyList<SaveAppointmentServiceItemDto> Services,
    string? Notes,
    bool ReminderEnabled
);