using LibrarySystem.Domain.Entities;


namespace LibrarySystem.Application.Interfaces.Services;

public interface IAuthorService
{
    Task<IReadOnlyList<Author>> GetAllAsync(
        CancellationToken cancellationToken = default);

    Task<Author?> GetByIdAsync(
        int id,
        CancellationToken cancellationToken = default);

    Task CreateAsync(
        string fullName,
        CancellationToken cancellationToken = default);

    Task UpdateAsync(
        int id,
        string fullName,
        CancellationToken cancellationToken = default);

    Task DeleteAsync(
        int id,
        CancellationToken cancellationToken = default);
}

