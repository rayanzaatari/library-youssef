using System.ComponentModel.DataAnnotations;

namespace LibrarySystem.Web.ViewModels;

public class CategoryViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Category_NameRequired")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Validation_StringLength")]
    [Display(Name = "Category_Name")]
    public string Name { get; set; } = string.Empty;
}
