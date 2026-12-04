using System.ComponentModel.DataAnnotations;

namespace BeautyManager.Web.ViewModels.Appointments;

public class AppointmentServiceItemViewModel
{
    public Guid? ItemId { get; set; }

    [Required(ErrorMessage = "Seleziona un trattamento.")]
    public Guid? ServiceId { get; set; }

    [Range(1, 1440,
        ErrorMessage = "Inserisci una durata valida.")]
    public int? DurationMinutes { get; set; }

    [Range(typeof(decimal), "0", "99999999.99",
        ParseLimitsInInvariantCulture = true,
        ConvertValueInInvariantCulture = true,
        ErrorMessage = "Inserisci un prezzo valido.")]
    public decimal? Price { get; set; }
}