using System.ComponentModel.DataAnnotations;

namespace LibrarySystem.Web.ViewModels;

public class StockAdjustmentViewModel
{
    public int BookId { get; set; }

    [Required(ErrorMessage = "Validation_Required")]
    [Range(1, int.MaxValue, ErrorMessage = "Validation_Range")]
    [Display(Name = "Book_Quantity")]
    public int Quantity { get; set; }

    [Required(ErrorMessage = "Validation_Required")]
    [Display(Name = "Book_Operation")]
    public bool IsAddition { get; set; } = true;

    [Required(ErrorMessage = "Validation_Required")]
    [StringLength(250, ErrorMessage = "Validation_MaxLength")]
    [Display(Name = "Book_Reason")]
    public string Reason { get; set; } = string.Empty;

    public string BookTitle { get; set; } = string.Empty;
}