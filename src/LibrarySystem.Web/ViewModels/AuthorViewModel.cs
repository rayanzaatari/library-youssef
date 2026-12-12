using System.ComponentModel.DataAnnotations;

namespace LibrarySystem.Web.ViewModels;

public class AuthorViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Author name is required.")]
    [StringLength(150, MinimumLength = 2)]
    [Display(Name = "Full Name")]
    public string FullName { get; set; } = string.Empty;
}
