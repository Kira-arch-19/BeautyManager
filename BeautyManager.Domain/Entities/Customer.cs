using BeautyManager.Domain.Common;
using BeautyManager.Domain.Exceptions;
using System.Text.RegularExpressions;

namespace BeautyManager.Domain.Entities;

public class Customer : BaseEntity
{
    public string FirstName { get; private set; } = null!;
    public string LastName { get; private set; } = null!;
    public string PhoneNumber { get; private set; } = null!;
    public string? Email { get; private set; }
    public string? Notes { get; private set; }

    public bool IsActive { get; private set; } = true;

    public bool WhatsAppOptIn { get; private set; }
    public DateTime? WhatsAppOptInAt { get; private set; }

    public string FullName => $"{FirstName} {LastName}";

    protected Customer() { }

    public Customer(
        string firstName,
        string lastName,
        string phoneNumber,
        string? email = null,
        string? notes = null)
    {
        UpdatePersonalData(
            firstName,
            lastName,
            phoneNumber,
            email,
            notes);
    }

    public void UpdatePersonalData(
        string firstName,
        string lastName,
        string phoneNumber,
        string? email,
        string? notes)
    {
        if (string.IsNullOrWhiteSpace(firstName))
            throw new DomainException("Il nome è obbligatorio.");

        if (string.IsNullOrWhiteSpace(lastName))
            throw new DomainException("Il cognome è obbligatorio.");

        var normalizedPhone = NormalizePhone(phoneNumber);

        if (PhoneNumber != normalizedPhone)
            RevokeWhatsAppConsent();

        FirstName = firstName.Trim();
        LastName = lastName.Trim();
        PhoneNumber = normalizedPhone;
        Email = email?.Trim();
        Notes = notes?.Trim();

        MarkAsUpdated();
    }

    public void GrantWhatsAppConsent()
    {
        if (!IsActive)
            throw new DomainException("Cliente non attivo.");

        WhatsAppOptIn = true;
        WhatsAppOptInAt = DateTime.UtcNow;

        MarkAsUpdated();
    }

    public void RevokeWhatsAppConsent()
    {
        WhatsAppOptIn = false;
        MarkAsUpdated();
    }

    public void Deactivate()
    {
        IsActive = false;
        RevokeWhatsAppConsent();
        MarkAsUpdated();
    }

    public void Activate()
    {
        IsActive = true;
        MarkAsUpdated();
    }

    private static string NormalizePhone(string phone)
    {
        if (string.IsNullOrWhiteSpace(phone))
            throw new DomainException(
                "Il numero di telefono è obbligatorio.");

        var normalized = Regex.Replace(phone.Trim(), @"[\s().-]", "");

        if (normalized.StartsWith("00"))
            normalized = "+" + normalized[2..];

        if (!Regex.IsMatch(normalized, @"^\+[1-9]\d{6,14}$"))
            throw new DomainException(
                "Inserire il numero con prefisso internazionale.");

        return normalized;
    }
}