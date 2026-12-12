using LibrarySystem.Application.Interfaces.Repositories;
using LibrarySystem.Domain.Common;
using LibrarySystem.Domain.Entities;
using LibrarySystem.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace LibrarySystem.Infrastructure.Persistence.Repositories;

public class StockMovementRepository : IStockMovementRepository
{
    private readonly LibraryDbContext _context;

    public StockMovementRepository(LibraryDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<StockMovement>> GetAllAsync(
        CancellationToken cancellationToken = default)
    {
        return await _context.StockMovements
            .AsNoTracking()
            .Include(movement => movement.Book)
            .OrderByDescending(movement => movement.CreatedAtUtc)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<StockMovement>> GetByBookIdAsync(
        int bookId,
        CancellationToken cancellationToken = default)
    {
        return await _context.StockMovements
            .AsNoTracking()
            .Where(movement => movement.BookId == bookId)
            .OrderByDescending(movement => movement.CreatedAtUtc)
            .ToListAsync(cancellationToken);
    }

    public async Task RecordStockChangeAsync(
        Book book,
        StockMovement stockMovement,
        CancellationToken cancellationToken = default)
    {
        await _context.StockMovements.AddAsync(
            stockMovement, cancellationToken);

        try
        {
            await _context.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateConcurrencyException)
        {
            throw new DomainException("Stock_ConcurrencyConflict");
        }
    }
}
