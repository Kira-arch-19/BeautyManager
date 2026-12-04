using System.ComponentModel.DataAnnotations;

namespace BeautyManager.Web.ViewModels.Appointments;

public class AppointmentCancelViewModel
{
    public Guid Id { get; set; }

    [StringLength(500,
        ErrorMessage = "La motivazione non può superare 500 caratteri.")]
    [Display(Name = "Motivo dell'annullamento")]
    public string? Reason { get; set; }
}