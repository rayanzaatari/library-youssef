using LibrarySystem.Domain.Common;
using LibrarySystem.Domain.Entities;

namespace LibrarySystem.Tests.Domain;

public class LoanTests
{
    [Fact]
    public void Return_ShouldRecordReturnDate()
    {
        var borrowedAt = new DateTime(2026, 12, 1, 10, 0, 0, DateTimeKind.Utc);
        var returnedAt = new DateTime(2026, 12, 5, 12, 0, 0, DateTimeKind.Utc);
        var loan = new Loan(1, "borrower-1", borrowedAt, 14);

        loan.Return(returnedAt);

        Assert.Equal(returnedAt, loan.ReturnedAtUtc);
    }

    [Fact]
    public void Return_ShouldRejectReturningAnAlreadyReturnedLoan()
    {
        var borrowedAt = new DateTime(2026, 12, 1, 10, 0, 0, DateTimeKind.Utc);
        var loan = new Loan(1, "borrower-1", borrowedAt, 14);

        loan.Return(borrowedAt.AddDays(2));

        var exception = Assert.Throws<DomainException>(
            () => loan.Return(borrowedAt.AddDays(3)));

        Assert.Equal("Loan_AlreadyReturned", exception.Code);
    }

    [Fact]
    public void IsOverdue_ShouldReturnTrueWhenDueDateHasPassedAndLoanIsActive()
    {
        var borrowedAt = new DateTime(2026, 12, 1, 10, 0, 0, DateTimeKind.Utc);
        var loan = new Loan(1, "borrower-1", borrowedAt, 14);

        Assert.True(loan.IsOverdue(borrowedAt.AddDays(15)));
    }

    [Fact]
    public void IsOverdue_ShouldReturnFalseWhenLoanHasBeenReturned()
    {
        var borrowedAt = new DateTime(2026, 12, 1, 10, 0, 0, DateTimeKind.Utc);
        var loan = new Loan(1, "borrower-1", borrowedAt, 14);
        loan.Return(borrowedAt.AddDays(5));

        Assert.False(loan.IsOverdue(borrowedAt.AddDays(20)));
    }
}
