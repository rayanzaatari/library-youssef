using LibrarySystem.Domain.Entities;

namespace LibrarySystem.Application.Interfaces.Services;

public interface IBookService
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

    Task CreateAsync(
        string isbn,
        string title,
        int authorId,
        int categoryId,
        int openingStock,
        string createdByUserId,
        CancellationToken cancellationToken = default);

    Task UpdateAsync(
        int id,
        string isbn,
        string title,
        int authorId,
        int categoryId,
        CancellationToken cancellationToken = default);

    Task DeleteAsync(
        int id,
        CancellationToken cancellationToken = default);
}
