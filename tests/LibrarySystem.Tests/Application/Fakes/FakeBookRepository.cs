using LibrarySystem.Application.Interfaces.Repositories;
using LibrarySystem.Domain.Entities;

namespace LibrarySystem.Tests.Application.Fakes;

public class FakeBookRepository : IBookRepository
{
    private readonly List<Book> _books = [];

    public void AddBook(Book book) => _books.Add(book);

    public Task<IReadOnlyList<Book>> GetAllAsync(CancellationToken cancellationToken = default)
        => Task.FromResult<IReadOnlyList<Book>>(_books);

    public Task<IReadOnlyList<Book>> SearchAsync(string? searchTerm, int? categoryId, CancellationToken cancellationToken = default)
        => Task.FromResult<IReadOnlyList<Book>>(_books);

    public Task<Book?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        => Task.FromResult(_books.FirstOrDefault(book => book.Id == id));

    public Task AddAsync(Book book, CancellationToken cancellationToken = default)
    {
        _books.Add(book);
        return Task.CompletedTask;
    }

    public Task AddWithOpeningMovementAsync(Book book, StockMovement movement, CancellationToken cancellationToken = default)
    {
        _books.Add(book);
        return Task.CompletedTask;
    }

    public Task UpdateAsync(Book book, CancellationToken cancellationToken = default)
        => Task.CompletedTask;

    public Task DeleteAsync(Book book, CancellationToken cancellationToken = default)
    {
        _books.Remove(book);
        return Task.CompletedTask;
    }

    public Task<bool> ExistsByIsbnAsync(string isbn, int? excludingBookId = null, CancellationToken cancellationToken = default)
        => Task.FromResult(_books.Any(book =>
            book.Isbn == isbn && book.Id != excludingBookId));
}
