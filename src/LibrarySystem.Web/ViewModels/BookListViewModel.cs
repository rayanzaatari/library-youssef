namespace LibrarySystem.Web.ViewModels;

public class BookListViewModel
{
    public int Id { get; set; }
    public string Isbn { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string AuthorName { get; set; } = string.Empty;
    public string CategoryName { get; set; } = string.Empty;
    public int TotalCopies { get; set; }
    public int AvailableCopies { get; set; }

    public IReadOnlyList<StockMovementViewModel> StockMovements { get; set; }
        = [];
}
