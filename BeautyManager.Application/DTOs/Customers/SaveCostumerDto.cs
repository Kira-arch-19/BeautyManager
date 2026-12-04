namespace BeautyManager.Application.DTOs.Customers;

public sealed record SaveCustomerDto(
    string FirstName,
    string LastName,
    string PhoneNumber,
    string? Email,
    string? Notes,
    bool WhatsAppOptIn);