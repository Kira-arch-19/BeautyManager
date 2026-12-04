namespace BeautyManager.Domain.Entities;

public sealed record AppointmentServiceSelection(
    Guid ServiceId,
    string ServiceName,
    string ServiceColor,
    int DurationMinutes,
    decimal Price
);