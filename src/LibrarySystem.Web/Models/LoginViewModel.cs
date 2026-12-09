using System.ComponentModel.DataAnnotations;

namespace LibrarySystem.Web.ViewModels;

public class LoginViewModel
{
    [Display(Name = "Account_Email")]
    [Required(ErrorMessage = "Validation_Required")]
    [EmailAddress(ErrorMessage = "Validation_Email")]
    public string Email { get; set; } = string.Empty;

    [Display(Name = "Account_Password")]
    [Required(ErrorMessage = "Validation_Required")]
    [DataType(DataType.Password)]
    public string Password { get; set; } = string.Empty;

    [Display(Name = "Account_RememberMe")]
    public bool RememberMe { get; set; }
}