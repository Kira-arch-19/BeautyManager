namespace BeautyManager.Application.DTOs.Appointments;

public sealed record SaveAppointmentServiceItemDto(
    Guid ServiceId,
    int? DurationMinutes = null,
    decimal? Price = null,
    Guid? ItemId = null
);