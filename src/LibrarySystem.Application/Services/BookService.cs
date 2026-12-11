using LibrarySystem.Application.Interfaces.Repositories;
using LibrarySystem.Application.Interfaces.Services;
using LibrarySystem.Domain.Common;
using LibrarySystem.Domain.Entities;

namespace LibrarySystem.Application.Services;

public class BookService : IBookService
{
    private readonly IBookRepository _bookRepository;
    private readonly IAuthorRepository _authorRepository;
    private readonly ICategoryRepository _categoryRepository;

    public BookService(
        IBookRepository bookRepository,
        IAuthorRepository authorRepository,
        ICategoryRepository categoryRepository)
    {
        _bookRepository = bookRepository;
        _authorRepository = authorRepository;
        _categoryRepository = categoryRepository;
    }

    public Task<IReadOnlyList<Book>> GetAllAsync(
        CancellationToken cancellationToken = default)
    {
        return _bookRepository.GetAllAsync(cancellationToken);
    }

    public Task<IReadOnlyList<Book>> SearchAsync(
        string? searchTerm,
        int? categoryId,
        CancellationToken cancellationToken = default)
    {
        return _bookRepository.SearchAsync(
            searchTerm, categoryId, cancellationToken);
    }

    public async Task<Book?> GetByIdAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        return await _bookRepository.GetByIdAsync(id, cancellationToken);
    }

    public async Task CreateAsync(
        string isbn,
        string title,
        int authorId,
        int categoryId,
        int openingStock,
        string createdByUserId,
        CancellationToken cancellationToken = default)
    {
        if (openingStock <= 0)
            throw new DomainException("Stock_QuantityMustBePositive");

        ArgumentException.ThrowIfNullOrWhiteSpace(createdByUserId);

        if (await _bookRepository.ExistsByIsbnAsync(
            isbn, cancellationToken: cancellationToken))
            throw new DomainException("Book_IsbnAlreadyExists");

        if (await _authorRepository.GetByIdAsync(authorId, cancellationToken) is null)
            throw new DomainException("Author_NotFound");

        if (await _categoryRepository.GetByIdAsync(categoryId, cancellationToken) is null)
            throw new DomainException("Category_NotFound");

        var book = new Book(isbn, title, authorId, categoryId);
        book.AddCopies(openingStock);

        var openingMovement = new StockMovement(
            book,
            openingStock,
            "Opening stock",
            createdByUserId,
            DateTime.UtcNow);

        await _bookRepository.AddWithOpeningMovementAsync(
            book, openingMovement, cancellationToken);
    }

    public async Task UpdateAsync(
        int id,
        string isbn,
        string title,
        int authorId,
        int categoryId,
        CancellationToken cancellationToken = default)
    {
        var book = await _bookRepository.GetByIdAsync(id, cancellationToken)
            ?? throw new DomainException("Book_NotFound");

        if (await _bookRepository.ExistsByIsbnAsync(
            isbn, id, cancellationToken))
            throw new DomainException("Book_IsbnAlreadyExists");

        if (await _authorRepository.GetByIdAsync(authorId, cancellationToken) is null)
            throw new DomainException("Author_NotFound");

        if (await _categoryRepository.GetByIdAsync(categoryId, cancellationToken) is null)
            throw new DomainException("Category_NotFound");

        book.UpdateDetails(isbn, title, authorId, categoryId);

        await _bookRepository.UpdateAsync(book, cancellationToken);
    }

    public async Task DeleteAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        var book = await _bookRepository.GetByIdAsync(id, cancellationToken)
            ?? throw new DomainException("Book_NotFound");

        await _bookRepository.DeleteAsync(book, cancellationToken);
    }
}
