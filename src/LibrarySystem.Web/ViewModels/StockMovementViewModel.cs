namespace LibrarySystem.Web.ViewModels;

public class StockMovementViewModel
{
    public int Id { get; set; }
    public int Quantity { get; set; }
    public string Reason { get; set; } = string.Empty;
    public string CreatedByUserId { get; set; } = string.Empty;
    public DateTime CreatedAtUtc { get; set; }
}
