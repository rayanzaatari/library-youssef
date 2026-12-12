using System.ComponentModel.DataAnnotations;

namespace LibrarySystem.Web.ViewModels;

public class RegisterViewModel
{
    [Display(Name = "Account_FullName")]
    [Required(ErrorMessage = "Validation_Required")]
    public string FullName { get; set; } = string.Empty;

    [Display(Name = "Account_Email")]
    [Required(ErrorMessage = "Validation_Required")]
    [EmailAddress(ErrorMessage = "Validation_Email")]
    public string Email { get; set; } = string.Empty;

    [Display(Name = "Account_Password")]
    [Required(ErrorMessage = "Validation_Required")]
    [DataType(DataType.Password)]
    public string Password { get; set; } = string.Empty;

    [Display(Name = "Account_ConfirmPassword")]
    [Required(ErrorMessage = "Validation_Required")]
    [DataType(DataType.Password)]
    [Compare(nameof(Password), ErrorMessage = "Validation_PasswordsDoNotMatch")]
    public string ConfirmPassword { get; set; } = string.Empty;
}