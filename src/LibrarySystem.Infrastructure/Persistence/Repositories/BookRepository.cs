
using LibrarySystem.Application.Interfaces.Repositories;
using LibrarySystem.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace LibrarySystem.Infrastructure.Persistence.Repositories;

public class BookRepository : IBookRepository
{
    private readonly LibraryDbContext _context;

    public BookRepository(LibraryDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<Book>> GetAllAsync(
        CancellationToken cancellationToken = default)
    {
        return await _context.Books
            .AsNoTracking()
            .Include(book => book.Author)
            .Include(book => book.Category)
            .OrderBy(book => book.Title)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Book>> SearchAsync(
        string? searchTerm,
        int? categoryId,
        CancellationToken cancellationToken = default)
    {
        var query = _context.Books
            .AsNoTracking()
            .Include(book => book.Author)
            .Include(book => book.Category)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            searchTerm = searchTerm.Trim();

            query = query.Where(book =>
                book.Title.Contains(searchTerm) ||
                book.Isbn.Contains(searchTerm) ||
                (book.Author != null &&
                 book.Author.FullName.Contains(searchTerm)));
        }

        if (categoryId.HasValue)
        {
            query = query.Where(book => book.CategoryId == categoryId.Value);
        }

        return await query
            .OrderBy(book => book.Title)
            .ToListAsync(cancellationToken);
    }

    public async Task<Book?> GetByIdAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        return await _context.Books
            .Include(book => book.Author)
            .Include(book => book.Category)
            .FirstOrDefaultAsync(book => book.Id == id, cancellationToken);
    }

    public async Task AddWithOpeningMovementAsync(
        Book book,
        StockMovement movement,
        CancellationToken cancellationToken = default)
    {
        await _context.Books.AddAsync(book, cancellationToken);
        await _context.StockMovements.AddAsync(movement, cancellationToken);

        await _context.SaveChangesAsync(cancellationToken);
    }
    public async Task AddAsync(
        Book book,
        CancellationToken cancellationToken = default)
    {
        await _context.Books.AddAsync(book, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateAsync(
        Book book,
        CancellationToken cancellationToken = default)
    {
        _context.Books.Update(book);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(
        Book book,
        CancellationToken cancellationToken = default)
    {
        _context.Books.Remove(book);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public Task<bool> ExistsByIsbnAsync(
        string isbn,
        int? excludingBookId = null,
        CancellationToken cancellationToken = default)
    {
        return _context.Books.AnyAsync(
            book => book.Isbn == isbn &&
                    (!excludingBookId.HasValue ||
                     book.Id != excludingBookId.Value),
            cancellationToken);
    }
}
