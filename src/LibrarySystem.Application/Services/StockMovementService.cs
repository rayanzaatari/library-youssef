using LibrarySystem.Application.Interfaces.Repositories;
using LibrarySystem.Application.Interfaces.Services;
using LibrarySystem.Domain.Common;
using LibrarySystem.Domain.Entities;

namespace LibrarySystem.Application.Services;

public class StockMovementService : IStockMovementService
{
    private readonly IStockMovementRepository _stockMovementRepository;
    private readonly IBookRepository _bookRepository;
    private readonly TimeProvider _timeProvider;

    public StockMovementService(
        IStockMovementRepository stockMovementRepository,
        IBookRepository bookRepository,
        TimeProvider timeProvider)
    {
        _stockMovementRepository = stockMovementRepository;
        _bookRepository = bookRepository;
        _timeProvider = timeProvider;
    }

    public Task<IReadOnlyList<StockMovement>> GetAllAsync(
        CancellationToken cancellationToken = default)
    {
        return _stockMovementRepository.GetAllAsync(cancellationToken);
    }

    public Task<IReadOnlyList<StockMovement>> GetByBookIdAsync(
        int bookId,
        CancellationToken cancellationToken = default)
    {
        return _stockMovementRepository.GetByBookIdAsync(
            bookId, cancellationToken);
    }

    public async Task RecordAsync(
        int bookId,
        int quantity,
        string reason,
        string createdByUserId,
        CancellationToken cancellationToken = default)
    {
        if (quantity == 0 || quantity == int.MinValue)
            throw new DomainException("StockMovement_InvalidQuantity");

        var book = await _bookRepository.GetByIdAsync(
            bookId, cancellationToken)
            ?? throw new DomainException("Book_NotFound");

        if (quantity > 0)
        {
            book.AddCopies(quantity);
        }
        else
        {
            book.RemoveCopies(-quantity);
        }

        var movement = new StockMovement(
            bookId,
            quantity,
            reason,
            createdByUserId,
            _timeProvider.GetUtcNow().UtcDateTime);

        await _stockMovementRepository.RecordStockChangeAsync(
            book, movement, cancellationToken);
    }
}
