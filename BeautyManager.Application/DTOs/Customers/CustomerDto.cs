namespace BeautyManager.Application.DTOs.Customers;

public sealed record CustomerDto(
    Guid Id,
    string FirstName,
    string LastName,
    string PhoneNumber,
    string? Email,
    string? Notes,
    bool IsActive,
    bool WhatsAppOptIn,
    DateTime? WhatsAppOptInAt,
    DateTime CreatedAt)
{
    public string FullName => $"{FirstName} {LastName}";

    public string WhatsAppUrl =>
        $"https://wa.me/{PhoneNumber.TrimStart('+')}";
}