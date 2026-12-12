using LibrarySystem.Application.Interfaces.Repositories;
using LibrarySystem.Application.Interfaces.Services;
using LibrarySystem.Domain.Common;
using LibrarySystem.Domain.Entities;

namespace LibrarySystem.Application.Services;

public class AuthorService : IAuthorService
{
    private readonly IAuthorRepository _authorRepository;

    public AuthorService(IAuthorRepository authorRepository)
    {
        _authorRepository = authorRepository;
    }

    public Task<IReadOnlyList<Author>> GetAllAsync(
        CancellationToken cancellationToken = default)
    {
        return _authorRepository.GetAllAsync(cancellationToken);
    }

    public async Task<Author?> GetByIdAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        return await _authorRepository.GetByIdAsync(id, cancellationToken);
    }

    public async Task CreateAsync(
        string fullName,
        CancellationToken cancellationToken = default)
    {
        var author = new Author(fullName);
        await _authorRepository.AddAsync(author, cancellationToken);
    }

    public async Task UpdateAsync(
        int id,
        string fullName,
        CancellationToken cancellationToken = default)
    {
        var author = await _authorRepository.GetByIdAsync(id, cancellationToken)
            ?? throw new DomainException("Author_NotFound");

        author.UpdateName(fullName);

        await _authorRepository.UpdateAsync(author, cancellationToken);
    }

    public async Task DeleteAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        var author = await _authorRepository.GetByIdAsync(id, cancellationToken)
            ?? throw new DomainException("Author_NotFound");

        if (await _authorRepository.HasBooksAsync(id, cancellationToken))
        {
            throw new DomainException("Author_CannotDeleteWithBooks");
        }

        await _authorRepository.DeleteAsync(author, cancellationToken);
    }
}
