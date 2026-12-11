using LibrarySystem.Domain.Entities;


namespace LibrarySystem.Application.Interfaces.Services;

public interface IStockMovementService
{
    Task<IReadOnlyList<StockMovement>> GetAllAsync(
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<StockMovement>> GetByBookIdAsync(
        int bookId,
        CancellationToken cancellationToken = default);

    Task RecordAsync(
        int bookId,
        int quantity,
        string reason,
        string createdByUserId,
        CancellationToken cancellationToken = default);
}

