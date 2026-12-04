using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using BeautyManager.Application.DTOs.Appointments;

namespace BeautyManager.Web.ViewModels.Appointments;

public class AppointmentCreateViewModel
{
    [Required(ErrorMessage = "Seleziona un cliente.")]
    [Display(Name = "Cliente")]
    public Guid? CustomerId { get; set; }

    [Required(ErrorMessage = "Seleziona un trattamento.")]
    [Display(Name = "Trattamento")]
    public Guid? ServiceId { get; set; }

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
    public decimal? Price { get; set; }

    [StringLength(4000)]
    [Display(Name = "Note")]
    public string? Notes { get; set; }

    [Display(Name = "Abilita promemoria WhatsApp")]
    public bool ReminderEnabled { get; set; } = true;

    [ValidateNever]
    public AppointmentOptionsDto Options
        { get; set; } = null!;
}