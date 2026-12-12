using LibrarySystem.Domain.Common;

namespace LibrarySystem.Domain.Entities;

public class StockMovement
{
    private StockMovement() { }

    public StockMovement(
        int bookId,
        int quantity,
        string reason,
        string createdByUserId,
        DateTime nowUtc)
    {
        if (quantity == 0)
            throw new DomainException("StockMovement_InvalidQuantity");

        ArgumentException.ThrowIfNullOrWhiteSpace(reason);
        ArgumentException.ThrowIfNullOrWhiteSpace(createdByUserId);

        BookId = bookId;
        Quantity = quantity;
        Reason = reason.Trim();
        CreatedByUserId = createdByUserId.Trim();
        CreatedAtUtc = nowUtc;
    }

    public StockMovement(
        Book book,
        int quantity,
        string reason,
        string createdByUserId,
        DateTime nowUtc)
        : this(
            book?.Id ?? throw new ArgumentNullException(nameof(book)),
            quantity,
            reason,
            createdByUserId,
            nowUtc)
    {
        Book = book;
    }

    public int Id { get; private set; }
    public int BookId { get; private set; }
    public Book? Book { get; private set; }
    public int Quantity { get; private set; }
    public string Reason { get; private set; } = string.Empty;
    public string CreatedByUserId { get; private set; } = string.Empty;
    public DateTime CreatedAtUtc { get; private set; }
}
