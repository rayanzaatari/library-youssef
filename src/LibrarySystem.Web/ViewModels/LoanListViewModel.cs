namespace LibrarySystem.Web.ViewModels;

public class LoanListViewModel
{
    public int Id { get; set; }
    public string BorrowerName { get; set; } = string.Empty;
    public string BookTitle { get; set; } = string.Empty;
    public DateTime BorrowedAtUtc { get; set; }
    public DateTime DueAtUtc { get; set; }
    public DateTime? ReturnedAtUtc { get; set; }
    public bool IsOverdue { get; set; }
}
