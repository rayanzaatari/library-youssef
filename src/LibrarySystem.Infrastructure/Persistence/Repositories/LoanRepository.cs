using LibrarySystem.Application.Interfaces.Repositories;
using LibrarySystem.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace LibrarySystem.Infrastructure.Persistence.Repositories;

public class LoanRepository : ILoanRepository
{
    private readonly LibraryDbContext _context;

    public LoanRepository(LibraryDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<Loan>> GetAllAsync(
        CancellationToken cancellationToken = default)
    {
        return await _context.Loans
            .AsNoTracking()
            .Include(loan => loan.Book)
                .ThenInclude(book => book!.Author)
            .Include(loan => loan.Book)
                .ThenInclude(book => book!.Category)
            .OrderByDescending(loan => loan.BorrowedAtUtc)
            .ToListAsync(cancellationToken);
    }

    public Task<Loan?> GetByIdAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        return _context.Loans
            .Include(loan => loan.Book)
            .FirstOrDefaultAsync(
                loan => loan.Id == id,
                cancellationToken);
    }

    public async Task AddAsync(
        Loan loan,
        CancellationToken cancellationToken = default)
    {
        await _context.Loans.AddAsync(loan, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateAsync(
        Loan loan,
        CancellationToken cancellationToken = default)
    {
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Loan>> GetByBorrowerIdAsync(
        string borrowerId,
        CancellationToken cancellationToken = default)
    {
        return await _context.Loans
            .AsNoTracking()
            .Include(loan => loan.Book)
            .Where(loan => loan.BorrowerId == borrowerId)
            .OrderByDescending(loan => loan.BorrowedAtUtc)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Loan>> GetOverdueAsync(
        DateTime nowUtc,
        CancellationToken cancellationToken = default)
    {
        return await _context.Loans
            .AsNoTracking()
            .Include(loan => loan.Book)
                .ThenInclude(book => book!.Author)
            .Include(loan => loan.Book)
                .ThenInclude(book => book!.Category)
            .Where(loan =>
                loan.ReturnedAtUtc == null &&
                loan.DueAtUtc < nowUtc)
            .OrderBy(loan => loan.DueAtUtc)
            .ToListAsync(cancellationToken);
    }
}
