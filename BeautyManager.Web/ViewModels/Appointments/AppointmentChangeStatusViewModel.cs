using System.ComponentModel.DataAnnotations;
using BeautyManager.Domain.Enums;

namespace BeautyManager.Web.ViewModels.Appointments;

public class AppointmentChangeStatusViewModel
{
    public Guid Id { get; set; }

    [Required(ErrorMessage = "Seleziona uno stato.")]
    [EnumDataType(typeof(AppointmentStatus))]
    [Display(Name = "Stato appuntamento")]
    public AppointmentStatus? Status { get; set; }

    [StringLength(500)]
    [Display(Name = "Motivo annullamento")]
    public string? CancellationReason { get; set; }
}