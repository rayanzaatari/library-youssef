using LibrarySystem.Domain.Entities;

namespace LibrarySystem.Application.Interfaces.Repositories;

public interface IBookRepository
{
    Task<IReadOnlyList<Book>> GetAllAsync(
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Book>> SearchAsync(
        string? searchTerm,
        int? categoryId,
        CancellationToken cancellationToken = default);

    Task<Book?> GetByIdAsync(
        int id,
        CancellationToken cancellationToken = default);

    Task AddAsync(
        Book book,
        CancellationToken cancellationToken = default);

    Task AddWithOpeningMovementAsync(
        Book book,
        StockMovement movement,
        CancellationToken cancellationToken = default);

    Task UpdateAsync(
        Book book,
        CancellationToken cancellationToken = default);

    Task DeleteAsync(
        Book book,
        CancellationToken cancellationToken = default);

    Task<bool> ExistsByIsbnAsync(
        string isbn,
        int? excludingBookId = null,
        CancellationToken cancellationToken = default);
}
