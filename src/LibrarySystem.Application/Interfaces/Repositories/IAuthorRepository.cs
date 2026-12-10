using LibrarySystem.Domain.Entities;

namespace LibrarySystem.Application.Interfaces.Repositories;

public interface IAuthorRepository
{
    Task<IReadOnlyList<Author>> GetAllAsync(
        CancellationToken cancellationToken = default);

    Task<Author?> GetByIdAsync(
        int id,
        CancellationToken cancellationToken = default);

    Task AddAsync(
        Author author,
        CancellationToken cancellationToken = default);

    Task UpdateAsync(
        Author author,
        CancellationToken cancellationToken = default);

    Task DeleteAsync(
        Author author,
        CancellationToken cancellationToken = default);

    Task<bool> HasBooksAsync(
        int authorId,
        CancellationToken cancellationToken = default);
}
