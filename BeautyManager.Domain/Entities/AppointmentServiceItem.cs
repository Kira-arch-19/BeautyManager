using BeautyManager.Domain.Common;
using BeautyManager.Domain.Exceptions;

namespace BeautyManager.Domain.Entities;

public class AppointmentServiceItem : BaseEntity
{
    public Guid AppointmentId { get; private set; }

    public Guid ServiceId { get; private set; }

    public string ServiceName { get; private set; } = null!;

    public string ServiceColor { get; private set; } = "#D8B4C8";

    public int DurationMinutes { get; private set; }

    public decimal Price { get; private set; }

    public int SortOrder { get; private set; }

    // Navigation properties

    public Appointment Appointment
        { get; private set; } = null!;

    public Service Service
        { get; private set; } = null!;

    // EF Core constructor

    protected AppointmentServiceItem() { }

    public AppointmentServiceItem(
        Guid appointmentId,
        Guid serviceId,
        string serviceName,
        string serviceColor,
        int durationMinutes,
        decimal price,
        int sortOrder)
    {
        if (appointmentId == Guid.Empty)
        {
            throw new DomainException(
                "Appuntamento non valido.");
        }

        if (serviceId == Guid.Empty)
        {
            throw new DomainException(
                "Trattamento non valido.");
        }

        if (string.IsNullOrWhiteSpace(serviceName) ||
            serviceName.Trim().Length > 150)
        {
            throw new DomainException(
                "Nome trattamento non valido.");
        }

        if (string.IsNullOrWhiteSpace(serviceColor) ||
            !System.Text.RegularExpressions.Regex.IsMatch(
                serviceColor, "^#[0-9A-Fa-f]{6}$"))
        {
            throw new DomainException(
                "Colore trattamento non valido.");
        }

        AppointmentId = appointmentId;
        ServiceId = serviceId;
        ServiceName = serviceName.Trim();
        ServiceColor = serviceColor;

        Update(durationMinutes, price, sortOrder);
    }

    internal void Update(
        int durationMinutes,
        decimal price,
        int sortOrder)
    {
        if (durationMinutes < 1 ||
            durationMinutes > 1440)
        {
            throw new DomainException(
                "Durata trattamento non valida.");
        }

        if (price < 0 ||
            price > 99999999.99m)
        {
            throw new DomainException(
                "Prezzo trattamento non valido.");
        }

        if (decimal.Round(price, 2) != price)
        {
            throw new DomainException(
                "Il prezzo può contenere al massimo " +
                "due cifre decimali.");
        }

        if (sortOrder < 0)
        {
            throw new DomainException(
                "Ordine trattamento non valido.");
        }

        DurationMinutes = durationMinutes;
        Price = price;
        SortOrder = sortOrder;

        MarkAsUpdated();
    }
}