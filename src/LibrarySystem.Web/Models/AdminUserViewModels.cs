using System.ComponentModel.DataAnnotations;

namespace LibrarySystem.Web.ViewModels;

public class AdminUserListItemViewModel
{
    public string Id { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public bool IsCurrentUser { get; set; }
}

public class CreateLibrarianViewModel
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
    [MinLength(8)]
    [DataType(DataType.Password)]
    public string Password { get; set; } = string.Empty;

    [Display(Name = "Account_ConfirmPassword")]
    [Required(ErrorMessage = "Validation_Required")]
    [DataType(DataType.Password)]
    [Compare(nameof(Password), ErrorMessage = "Validation_PasswordsDoNotMatch")]
    public string ConfirmPassword { get; set; } = string.Empty;
}

public class ChangeUserRoleViewModel
{
    [Required]
    public string UserId { get; set; } = string.Empty;

    [Required(ErrorMessage = "Validation_Required")]
    public string Role { get; set; } = string.Empty;
}