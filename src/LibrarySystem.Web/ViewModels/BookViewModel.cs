using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace LibrarySystem.Web.ViewModels;

public class BookViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Validation_Required")]
    [StringLength(20, ErrorMessage = "Validation_MaxLength")]
    [Display(Name = "Book_ISBN")]
    public string Isbn { get; set; } = string.Empty;

    [Required(ErrorMessage = "Validation_Required")]
    [StringLength(200, ErrorMessage = "Validation_MaxLength")]
    [Display(Name = "Book_Name")]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "Validation_Required")]
    [Range(1, int.MaxValue, ErrorMessage = "Validation_Range")]
    [Display(Name = "Book_Author")]
    public int AuthorId { get; set; }

    [Required(ErrorMessage = "Validation_Required")]
    [Range(1, int.MaxValue, ErrorMessage = "Validation_Range")]
    [Display(Name = "Book_Category")]
    public int CategoryId { get; set; }

    [Required(ErrorMessage = "Validation_Required")]
    [Range(1, int.MaxValue, ErrorMessage = "Validation_Range")]
    [Display(Name = "Book_OpeningStock")]
    public int OpeningStock { get; set; }

    public IEnumerable<SelectListItem> Authors { get; set; }
        = Enumerable.Empty<SelectListItem>();

    public IEnumerable<SelectListItem> Categories { get; set; }
        = Enumerable.Empty<SelectListItem>();
}
