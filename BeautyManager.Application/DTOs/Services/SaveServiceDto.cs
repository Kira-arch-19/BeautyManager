namespace BeautyManager.Application.DTOs.Services;

public sealed record SaveServiceDto(
    string Name,
    string? Description,
    int DurationMinutes,
    decimal Price,
    string Color);