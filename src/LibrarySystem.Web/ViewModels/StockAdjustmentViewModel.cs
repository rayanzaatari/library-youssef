using System.ComponentModel.DataAnnotations;

namespace LibrarySystem.Web.ViewModels;

public class StockAdjustmentViewModel
{
    public int BookId { get; set; }

    [Required]
    [Range(1, int.MaxValue)]
    public int Quantity { get; set; }

    [Required]
    public bool IsAddition { get; set; } = true;

    [Required]
    [StringLength(250)]
    public string Reason { get; set; } = string.Empty;

    public string BookTitle { get; set; } = string.Empty;
}
