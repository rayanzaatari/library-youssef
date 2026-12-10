using LibrarySystem.Domain.Entities;


namespace LibrarySystem.Application.Interfaces.Services;

public interface ICategoryService
{
    Task<IReadOnlyList<Category>> GetAllAsync(
        CancellationToken cancellationToken = default);

    Task<Category?> GetByIdAsync(
        int id,
        CancellationToken cancellationToken = default);

    Task CreateAsync(
        string name,
        CancellationToken cancellationToken = default);

    Task UpdateAsync(
        int id,
        string name,
        CancellationToken cancellationToken = default);

    Task DeleteAsync(
        int id,
        CancellationToken cancellationToken = default);
}

