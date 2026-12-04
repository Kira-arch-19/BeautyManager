using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using BeautyManager.Application.DTOs.Appointments;

namespace BeautyManager.Web.ViewModels.Appointments;

public class AppointmentCreateViewModel
{
    [Required(ErrorMessage = "Seleziona un cliente.")]
    [Display(Name = "Cliente")]
    public Guid? CustomerId { get; set; }

    [ValidateNever]
    public Guid? ServiceId { get; set; }

    [MinLength(1,
        ErrorMessage = "Seleziona almeno un trattamento.")]
    public List<AppointmentServiceItemViewModel> Services
        { get; set; } = new();

    [Required(ErrorMessage = "Inserisci la data.")]
    [DataType(DataType.Date)]
    [Display(Name = "Data appuntamento")]
    public DateTime? Date { get; set; }

    [Required(ErrorMessage = "Inserisci l'orario.")]
    [DataType(DataType.Time)]
    [Display(Name = "Ora di inizio")]
    public TimeOnly? StartTime { get; set; }

    [ValidateNever]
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