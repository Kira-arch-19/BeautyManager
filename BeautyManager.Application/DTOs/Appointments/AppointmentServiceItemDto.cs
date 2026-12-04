namespace BeautyManager.Application.DTOs.Appointments;

public sealed record AppointmentServiceItemDto(
    Guid Id,
    Guid ServiceId,
    string ServiceName,
    string ServiceColor,
    int DurationMinutes,
    decimal Price,
    int SortOrder
);