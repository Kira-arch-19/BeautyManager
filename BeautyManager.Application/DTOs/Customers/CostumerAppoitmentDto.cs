using BeautyManager.Domain.Enums;

namespace BeautyManager.Application.DTOs.Customers;

public sealed record CustomerAppointmentDto(
    Guid Id,
    string ServiceName,
    DateTime StartAt,
    DateTime EndAt,
    decimal Price,
    AppointmentStatus Status);