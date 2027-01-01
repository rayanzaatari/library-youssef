using System.Reflection;
using LibrarySystem.Application.Services;
using LibrarySystem.Domain.Common;
using LibrarySystem.Domain.Entities;
using LibrarySystem.Tests.Application.Fakes;

namespace LibrarySystem.Tests.Application;

public class LoanServiceTests
{
    private const string BorrowerId = "borrower-1";

    private static void SetId<T>(T entity, int id) where T : class
    {
        typeof(T).GetProperty("Id")!
            .SetValue(entity, id);
    }

    private static void SetBook(Loan loan, Book book)
    {
        typeof(Loan).GetProperty(nameof(Loan.Book))!
            .SetValue(loan, book);
    }

    private static (LoanService Service, FakeBookRepository Books, FakeLoanRepository Loans)
        CreateService()
    {
        var books = new FakeBookRepository();
        var loans = new FakeLoanRepository();
        var service = new LoanService(loans, books, TimeProvider.System);

        return (service, books, loans);
    }

    private static Book CreateBook(int id = 1, int copies = 5)
    {
        var book = new Book("9781234567890", "Test Book", 1, 1);
        SetId(book, id);
        if (copies > 0) book.AddCopies(copies);
        return book;
    }

    private static Loan CreateLoan(int bookId, string borrowerId = BorrowerId)
    {
        var loan = new Loan(bookId, borrowerId, DateTime.UtcNow, 14);
        SetId(loan, 1);
        return loan;
    }

    [Fact]
    public async Task BorrowAsync_ShouldCreateLoanAndDecreaseAvailableCopies()
    {
        var (service, books, loans) = CreateService();
        var book = CreateBook();
        books.AddBook(book);

        await service.BorrowAsync(1, BorrowerId);

        Assert.Equal(4, book.AvailableCopies);
        Assert.NotNull(loans.AddedLoan);
        Assert.Equal(1, loans.AddedLoan!.BookId);
        Assert.Equal(BorrowerId, loans.AddedLoan.BorrowerId);
        Assert.Null(loans.AddedLoan.ReturnedAtUtc);
    }

    [Fact]
    public async Task BorrowAsync_ShouldRejectWhenBookDoesNotExist()
    {
        var (service, _, _) = CreateService();

        var exception = await Assert.ThrowsAsync<DomainException>(
            () => service.BorrowAsync(99, BorrowerId));

        Assert.Equal("Loan_BookNotFound", exception.Code);
    }

    [Fact]
    public async Task BorrowAsync_ShouldRejectWhenBorrowerHasThreeActiveLoans()
    {
        var (service, books, loans) = CreateService();
        books.AddBook(CreateBook());

        for (var i = 1; i <= 3; i++)
        {
            loans.AddExistingLoan(CreateLoan(i, BorrowerId));
        }

        var exception = await Assert.ThrowsAsync<DomainException>(
            () => service.BorrowAsync(1, BorrowerId));

        Assert.Equal("Loan_MaxActiveLoans", exception.Code);
    }

    [Fact]
    public async Task BorrowAsync_ShouldRejectDuplicateActiveLoan()
    {
        var (service, books, loans) = CreateService();
        books.AddBook(CreateBook());
        loans.AddExistingLoan(CreateLoan(1));

        var exception = await Assert.ThrowsAsync<DomainException>(
            () => service.BorrowAsync(1, BorrowerId));

        Assert.Equal("Loan_DuplicateActive", exception.Code);
    }

    [Fact]
    public async Task BorrowAsync_ShouldAllowBorrowingAgainAfterPreviousLoanWasReturned()
    {
        var (service, books, loans) = CreateService();
        var book = CreateBook();
        books.AddBook(book);

        var previousLoan = CreateLoan(1);
        previousLoan.Return(DateTime.UtcNow);
        loans.AddExistingLoan(previousLoan);

        await service.BorrowAsync(1, BorrowerId);

        Assert.NotNull(loans.AddedLoan);
        Assert.Equal(4, book.AvailableCopies);
    }

    [Fact]
    public async Task BorrowAsync_ShouldRejectWhenNoCopiesAreAvailable()
    {
        var (service, books, _) = CreateService();
        var book = CreateBook(copies: 0);
        books.AddBook(book);

        var exception = await Assert.ThrowsAsync<DomainException>(
            () => service.BorrowAsync(1, BorrowerId));

        Assert.Equal("Loan_NoCopies", exception.Code);
    }

    [Fact]
    public async Task ReturnAsync_ShouldRejectWhenLoanDoesNotExist()
    {
        var (service, _, _) = CreateService();

        var exception = await Assert.ThrowsAsync<DomainException>(
            () => service.ReturnAsync(99));

        Assert.Equal("Loan_NotFound", exception.Code);
    }

    [Fact]
    public async Task ReturnAsync_ShouldRestoreBookCopyAndUpdateLoan()
    {
        var (service, _, loans) = CreateService();
        var book = CreateBook();
        book.CheckOut();

        var loan = CreateLoan(1);
        SetBook(loan, book);
        loans.AddExistingLoan(loan);

        await service.ReturnAsync(1);

        Assert.Equal(5, book.AvailableCopies);
        Assert.NotNull(loan.ReturnedAtUtc);
        Assert.Same(loan, loans.UpdatedLoan);
    }

    [Fact]
    public async Task ReturnAsync_ShouldRejectWhenLoanHasAlreadyBeenReturned()
    {
        var (service, _, loans) = CreateService();
        var book = CreateBook();
        book.CheckOut();

        var loan = CreateLoan(1);
        SetBook(loan, book);
        loan.Return(DateTime.UtcNow);
        loans.AddExistingLoan(loan);

        var exception = await Assert.ThrowsAsync<DomainException>(
            () => service.ReturnAsync(1));

        Assert.Equal("Loan_AlreadyReturned", exception.Code);
    }

    [Fact]
    public async Task ReturnAsync_ShouldRejectWhenLoanHasNoBookNavigation()
    {
        var (service, _, loans) = CreateService();
        loans.AddExistingLoan(CreateLoan(1));

        var exception = await Assert.ThrowsAsync<DomainException>(
            () => service.ReturnAsync(1));

        Assert.Equal("Loan_BookNotFound", exception.Code);
    }
}

