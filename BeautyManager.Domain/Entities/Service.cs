using BeautyManager.Domain.Common;
using BeautyManager.Domain.Exceptions;

namespace BeautyManager.Domain.Entities;

public class Service : BaseEntity
{
    public string Name { get; private set; } = null!;
    public string? Description { get; private set; }

    public int DurationMinutes { get; private set; }
    public decimal Price { get; private set; }

    public string Color { get; private set; } = "#D8B4C8";
    public bool IsActive { get; private set; } = true;

    protected Service() { }

    public Service(
        string name,
        int durationMinutes,
        decimal price,
        string? description = null,
        string color = "#D8B4C8")
    {
        Update(
            name,
            durationMinutes,
            price,
            description,
            color);
    }

    public void Update(
        string name,
        int durationMinutes,
        decimal price,
        string? description,
        string color)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException(
                "Il nome del trattamento è obbligatorio.");

        if (durationMinutes <= 0 || durationMinutes > 1440)
            throw new DomainException(
                "La durata del trattamento non è valida.");

        if (price < 0)
            throw new DomainException(
                "Il prezzo non può essere negativo.");

        if (string.IsNullOrWhiteSpace(color) ||
            !System.Text.RegularExpressions.Regex.IsMatch(
                color, @"^#[0-9A-Fa-f]{6}$"))
            throw new DomainException("Colore non valido.");

        Name = name.Trim();
        DurationMinutes = durationMinutes;
        Price = price;
        Description = description?.Trim();
        Color = color;

        MarkAsUpdated();
    }

    public void Deactivate()
    {
        IsActive = false;
        MarkAsUpdated();
    }

    public void Activate()
    {
        IsActive = true;
        MarkAsUpdated();
    }
}