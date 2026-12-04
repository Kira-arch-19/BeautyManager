using System.ComponentModel.DataAnnotations;

namespace BeautyManager.Web.ViewModels.Customers;

public class CustomerFormViewModel
{
    public Guid Id { get; set; }

    [Required(ErrorMessage = "Inserisci il nome.")]
    [StringLength(100)]
    [Display(Name = "Nome")]
    public string FirstName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Inserisci il cognome.")]
    [StringLength(100)]
    [Display(Name = "Cognome")]
    public string LastName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Inserisci il telefono.")]
    [StringLength(30)]
    [Display(Name = "Telefono")]
    public string PhoneNumber { get; set; } = "+39";

    [EmailAddress(ErrorMessage = "Email non valida.")]
    [StringLength(254)]
    [Display(Name = "Email")]
    public string? Email { get; set; }

    [StringLength(4000)]
    [Display(Name = "Note")]
    public string? Notes { get; set; }

    [Display(Name = "Autorizzazione promemoria WhatsApp")]
    public bool WhatsAppOptIn { get; set; }
}