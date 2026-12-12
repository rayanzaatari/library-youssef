namespace LibrarySystem.Web.ViewModels;

public class LoanCreateViewModel
{
    public string BorrowerId { get; set; } = string.Empty;

    public int BookId { get; set; }

    public List<Microsoft.AspNetCore.Mvc.Rendering.SelectListItem> Borrowers
        { get; set; } = [];

    public List<Microsoft.AspNetCore.Mvc.Rendering.SelectListItem> Books
        { get; set; } = [];
}
