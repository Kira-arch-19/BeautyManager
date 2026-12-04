using System.ComponentModel.DataAnnotations;

namespace BeautyManager.Web.ViewModels.Services;

public class ServiceFormViewModel
{
    public Guid Id { get; set; }

    [Required(ErrorMessage = "Inserisci il nome del trattamento.")]
    [StringLength(150)]
    [Display(Name = "Nome trattamento")]
    public string Name { get; set; } = string.Empty;

    [StringLength(2000)]
    [Display(Name = "Descrizione")]
    public string? Description { get; set; }

    [Required]
    [Range(1, 1440,
        ErrorMessage = "Inserisci una durata valida.")]
    [Display(Name = "Durata in minuti")]
    public int DurationMinutes { get; set; } = 30;

    [Required]
    [Range(typeof(decimal), "0", "99999999.99",
        ParseLimitsInInvariantCulture = true,
        ConvertValueInInvariantCulture = true,
        ErrorMessage = "Inserisci un prezzo valido.")]
    [Display(Name = "Prezzo (€)")]
    public decimal Price { get; set; }

    [Required]
    [RegularExpression("^#[0-9A-Fa-f]{6}$",
        ErrorMessage = "Seleziona un colore valido.")]
    [Display(Name = "Colore calendario")]
    public string Color { get; set; } = "#D8B4C8";
}