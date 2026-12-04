namespace BeautyManager.Application.DTOs.Appointments;

public sealed record CustomerOptionDto(
    Guid Id,
    string FullName,
    string PhoneNumber,
    bool WhatsAppOptIn);