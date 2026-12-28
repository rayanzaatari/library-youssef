using LibrarySystem.Domain.Entities;

namespace LibrarySystem.Application.Interfaces.Repositories;

public interface ILoanRepository
{
    Task<IReadOnlyList<Loan>> GetAllAsync(
        CancellationToken cancellationToken = default);

    Task<Loan?> GetByIdAsync(
        int id,
        CancellationToken cancellationToken = default);

    Task AddAsync(
        Loan loan,
        CancellationToken cancellationToken = default);

    Task UpdateAsync(
        Loan loan,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Loan>> GetByBorrowerIdAsync(
        string borrowerId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Loan>> GetOverdueAsync(
        DateTime nowUtc,
        CancellationToken cancellationToken = default);
}
