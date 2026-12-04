using System.ComponentModel.DataAnnotations;

namespace BeautyManager.Web.ViewModels.Account;

public class ChangePasswordViewModel
{
    [Required]
    [DataType(DataType.Password)]
    [Display(Name = "Password attuale")]
    public string CurrentPassword { get; set; } = string.Empty;

    [Required]
    [StringLength(128, MinimumLength = 10)]
    [DataType(DataType.Password)]
    [Display(Name = "Nuova password")]
    public string NewPassword { get; set; } = string.Empty;

    [Required]
    [DataType(DataType.Password)]
    [Compare(
        nameof(NewPassword),
        ErrorMessage = "Le password non coincidono.")]
    [Display(Name = "Conferma nuova password")]
    public string ConfirmPassword { get; set; } = string.Empty;
}