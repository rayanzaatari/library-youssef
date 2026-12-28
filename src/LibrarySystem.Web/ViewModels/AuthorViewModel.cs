using System.ComponentModel.DataAnnotations;

namespace LibrarySystem.Web.ViewModels;

public class AuthorViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Author_NameRequired")]
    [StringLength(150, MinimumLength = 2, ErrorMessage = "Validation_StringLength")]
    [Display(Name = "Author_FullName")]
    public string FullName { get; set; } = string.Empty;
}
