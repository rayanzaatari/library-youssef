using LibrarySystem.Application.Interfaces.Repositories;
using LibrarySystem.Application.Interfaces.Services;
using LibrarySystem.Domain.Common;
using LibrarySystem.Domain.Entities;

namespace LibrarySystem.Application.Services;

public class LoanService : ILoanService
{
    private const int LoanDurationDays = 14;
    private const int MaximumActiveLoans = 3;

    private readonly ILoanRepository _loanRepository;
    private readonly IBookRepository _bookRepository;

    public LoanService(
        ILoanRepository loanRepository,
        IBookRepository bookRepository)
    {
        _loanRepository = loanRepository;
        _bookRepository = bookRepository;
    }

    public Task<IReadOnlyList<Loan>> GetAllAsync(
        CancellationToken cancellationToken = default)
    {
        return _loanRepository.GetAllAsync(cancellationToken);
    }

    public Task<Loan?> GetByIdAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        return _loanRepository.GetByIdAsync(id, cancellationToken);
    }

    public Task<IReadOnlyList<Loan>> GetByBorrowerIdAsync(
        string borrowerId,
        CancellationToken cancellationToken = default)
    {
        return _loanRepository.GetByBorrowerIdAsync(
            borrowerId,
            cancellationToken);
    }

    public async Task BorrowAsync(
        int bookId,
        string borrowerId,
        CancellationToken cancellationToken = default)
    {
        var book = await _bookRepository.GetByIdAsync(
            bookId,
            cancellationToken);

        if (book is null)
        {
            throw new DomainException("Loan_BookNotFound");
        }

        var borrowerLoans = await _loanRepository.GetByBorrowerIdAsync(
            borrowerId,
            cancellationToken);

        var activeLoans = borrowerLoans
            .Where(loan => loan.ReturnedAtUtc is null)
            .ToList();

        if (activeLoans.Count >= MaximumActiveLoans)
        {
            throw new DomainException("Loan_MaxActiveLoans");
        }

        if (activeLoans.Any(loan => loan.BookId == bookId))
        {
            throw new DomainException("Loan_DuplicateActive");
        }

        book.CheckOut();

        var loan = new Loan(
            bookId,
            borrowerId,
            DateTime.UtcNow,
            LoanDurationDays);

        await _loanRepository.AddAsync(loan, cancellationToken);
    }

    public async Task ReturnAsync(
        int loanId,
        CancellationToken cancellationToken = default)
    {
        var loan = await _loanRepository.GetByIdAsync(
            loanId,
            cancellationToken);

        if (loan is null)
        {
            throw new DomainException("Loan_NotFound");
        }

        loan.Return(DateTime.UtcNow);

        if (loan.Book is null)
        {
            throw new DomainException("Loan_BookNotFound");
        }

        loan.Book.CheckIn();

        await _loanRepository.UpdateAsync(loan, cancellationToken);
    }
}

