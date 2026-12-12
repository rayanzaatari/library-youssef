using LibrarySystem.Application.Interfaces.Repositories;
using LibrarySystem.Domain.Entities;
using LibrarySystem.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace LibrarySystem.Infrastructure.Persistence.Repositories;

public class AuthorRepository : IAuthorRepository
{
    private readonly LibraryDbContext _context;

    public AuthorRepository(LibraryDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<Author>> GetAllAsync(
        CancellationToken cancellationToken = default)
    {
        return await _context.Authors
            .AsNoTracking()
            .OrderBy(author => author.FullName)
            .ToListAsync(cancellationToken);
    }

    public async Task<Author?> GetByIdAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        return await _context.Authors
            .FirstOrDefaultAsync(author => author.Id == id, cancellationToken);
    }

    public async Task AddAsync(
        Author author,
        CancellationToken cancellationToken = default)
    {
        await _context.Authors.AddAsync(author, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateAsync(
        Author author,
        CancellationToken cancellationToken = default)
    {
        _context.Authors.Update(author);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(
        Author author,
        CancellationToken cancellationToken = default)
    {
        _context.Authors.Remove(author);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public Task<bool> HasBooksAsync(
        int authorId,
        CancellationToken cancellationToken = default)
    {
        return _context.Books
            .AnyAsync(book => book.AuthorId == authorId, cancellationToken);
    }
}
