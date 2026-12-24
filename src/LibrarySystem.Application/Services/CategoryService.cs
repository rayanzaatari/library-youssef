using LibrarySystem.Application.Interfaces.Repositories;
using LibrarySystem.Application.Interfaces.Services;
using LibrarySystem.Domain.Common;
using LibrarySystem.Domain.Entities;

namespace LibrarySystem.Application.Services;

public class CategoryService : ICategoryService
{
    private readonly ICategoryRepository _categoryRepository;

    public CategoryService(ICategoryRepository categoryRepository)
    {
        _categoryRepository = categoryRepository;
    }

    public Task<IReadOnlyList<Category>> GetAllAsync(
        CancellationToken cancellationToken = default)
    {
        return _categoryRepository.GetAllAsync(cancellationToken);
    }

    public async Task<Category?> GetByIdAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        return await _categoryRepository.GetByIdAsync(id, cancellationToken);
    }

    public async Task CreateAsync(
        string name,
        CancellationToken cancellationToken = default)
    {
        var category = new Category(name);
        await _categoryRepository.AddAsync(category, cancellationToken);
    }

    public async Task UpdateAsync(
        int id,
        string name,
        CancellationToken cancellationToken = default)
    {
        var category = await _categoryRepository.GetByIdAsync(id, cancellationToken)
            ?? throw new DomainException("Category_NotFound");

        category.UpdateName(name);

        await _categoryRepository.UpdateAsync(category, cancellationToken);
    }

    public async Task DeleteAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        var category = await _categoryRepository.GetByIdAsync(id, cancellationToken)
            ?? throw new DomainException("Category_NotFound");

        if (await _categoryRepository.HasBooksAsync(id, cancellationToken))
        {
            throw new DomainException("Category_CannotDeleteWithBooks");
        }

        await _categoryRepository.DeleteAsync(category, cancellationToken);
    }
}
