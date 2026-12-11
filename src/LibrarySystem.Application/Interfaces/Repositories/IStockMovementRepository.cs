using LibrarySystem.Domain.Entities;

namespace LibrarySystem.Application.Interfaces.Repositories;

public interface IStockMovementRepository
{
    Task<IReadOnlyList<StockMovement>> GetAllAsync(
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<StockMovement>> GetByBookIdAsync(
        int bookId,
        CancellationToken cancellationToken = default);

    Task RecordStockChangeAsync(
        Book book,
        StockMovement stockMovement,
        CancellationToken cancellationToken = default);
}
