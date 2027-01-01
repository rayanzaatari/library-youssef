using LibrarySystem.Application.Interfaces.Repositories;
using LibrarySystem.Domain.Entities;

namespace LibrarySystem.Tests.Application.Fakes;

public class FakeLoanRepository : ILoanRepository
{
    private readonly List<Loan> _loans = [];

    public IReadOnlyList<Loan> Loans => _loans;
    public Loan? AddedLoan { get; private set; }
    public Loan? UpdatedLoan { get; private set; }

    public void AddExistingLoan(Loan loan) => _loans.Add(loan);

    public Task<IReadOnlyList<Loan>> GetAllAsync(CancellationToken cancellationToken = default)
        => Task.FromResult<IReadOnlyList<Loan>>(_loans);

    public Task<Loan?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        => Task.FromResult(_loans.FirstOrDefault(loan => loan.Id == id));

    public Task AddAsync(Loan loan, CancellationToken cancellationToken = default)
    {
        AddedLoan = loan;
        _loans.Add(loan);
        return Task.CompletedTask;
    }

    public Task UpdateAsync(Loan loan, CancellationToken cancellationToken = default)
    {
        UpdatedLoan = loan;
        return Task.CompletedTask;
    }

    public Task<IReadOnlyList<Loan>> GetByBorrowerIdAsync(string borrowerId, CancellationToken cancellationToken = default)
        => Task.FromResult<IReadOnlyList<Loan>>(
            _loans.Where(loan => loan.BorrowerId == borrowerId).ToList());

    public Task<IReadOnlyList<Loan>> GetOverdueAsync(
        DateTime nowUtc,
        CancellationToken cancellationToken = default)
        => Task.FromResult<IReadOnlyList<Loan>>(
            _loans
                .Where(loan =>
                    loan.ReturnedAtUtc == null &&
                    loan.DueAtUtc < nowUtc)
                .OrderBy(loan => loan.DueAtUtc)
                .ToList());
}