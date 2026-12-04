using System.ComponentModel.DataAnnotations;

namespace BeautyManager.Web.ViewModels.Account;

public class LoginViewModel
{
    [Required(ErrorMessage = "Inserisci la tua email.")]
    [EmailAddress(ErrorMessage = "Email non valida.")]
    [Display(Name = "Email")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Inserisci la password.")]
    [DataType(DataType.Password)]
    [Display(Name = "Password")]
    public string Password { get; set; } = string.Empty;

    [Display(Name = "Ricordami")]
    public bool RememberMe { get; set; }

    public string? ReturnUrl { get; set; }
}