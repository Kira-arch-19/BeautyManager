namespace BeautyManager.Application.DTOs.Appointments;

public sealed record ServiceOptionDto(
    Guid Id,
    string Name,
    int DurationMinutes,
    decimal Price,
    string Color);