using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace LibrarySystem.Web.ViewModels;

public class BookViewModel
{
    public int Id { get; set; }

    [Required]
    [StringLength(20)]
    public string Isbn { get; set; } = string.Empty;

    [Required]
    [StringLength(200)]
    public string Title { get; set; } = string.Empty;

    [Required]
    [Range(1, int.MaxValue)]
    [Display(Name = "Author")]
    public int AuthorId { get; set; }

    [Required]
    [Range(1, int.MaxValue)]
    [Display(Name = "Category")]
    public int CategoryId { get; set; }

    [Required]
    [Range(1, int.MaxValue)]
    [Display(Name = "Opening Stock")]
    public int OpeningStock { get; set; }

    public IEnumerable<SelectListItem> Authors { get; set; }
        = Enumerable.Empty<SelectListItem>();

    public IEnumerable<SelectListItem> Categories { get; set; }
        = Enumerable.Empty<SelectListItem>();
}
