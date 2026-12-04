using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace BeautyManager.Web.ViewModels.Appointments;

public class AppointmentEditViewModel
{
    public Guid Id { get; set; }

    [ValidateNever]
    public string CustomerName { get; set; } = string.Empty;

    [ValidateNever]
    public string ServiceName { get; set; } = string.Empty;

    [ValidateNever]
    public string ServiceColor { get; set; } = "#D8B4C8";

    public int DurationMinutes { get; set; }

    public bool CustomerWhatsAppOptIn { get; set; }

    [Required(ErrorMessage = "Inserisci la data.")]
    [DataType(DataType.Date)]
    [Display(Name = "Data appuntamento")]
    public DateTime? Date { get; set; }

    [Required(ErrorMessage = "Inserisci l'orario.")]
    [DataType(DataType.Time)]
    [Display(Name = "Ora di inizio")]
    public TimeOnly? StartTime { get; set; }

    [Range(typeof(decimal), "0", "99999999.99",
        ParseLimitsInInvariantCulture = true,
        ConvertValueInInvariantCulture = true,
        ErrorMessage = "Inserisci un prezzo valido.")]
    [Display(Name = "Prezzo (€)")]
    public decimal Price { get; set; }

    [StringLength(4000)]
    [Display(Name = "Note")]
    public string? Notes { get; set; }

    [Display(Name = "Abilita promemoria WhatsApp")]
    public bool ReminderEnabled { get; set; }
}