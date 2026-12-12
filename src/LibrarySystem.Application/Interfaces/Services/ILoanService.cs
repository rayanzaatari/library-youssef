using LibrarySystem.Domain.Entities;

namespace LibrarySystem.Application.Interfaces.Services;

public interface ILoanService
{
    Task<IReadOnlyList<Loan>> GetAllAsync(
        CancellationToken cancellationToken = default);

    Task<Loan?> GetByIdAsync(
        int id,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Loan>> GetByBorrowerIdAsync(
        string borrowerId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Loan>> GetOverdueAsync(
        CancellationToken cancellationToken = default);

    Task BorrowAsync(
        int bookId,
        string borrowerId,
        CancellationToken cancellationToken = default);

    Task ReturnAsync(
        int loanId,
        CancellationToken cancellationToken = default);
}
