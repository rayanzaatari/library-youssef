using LibrarySystem.Domain.Common;
using LibrarySystem.Domain.Entities;

namespace LibrarySystem.Tests;

public class LoanTests
{
    [Fact]
    public void IsOverdue_ReturnsTrue_WhenDueDateHasPassedAndLoanIsActive()
    {
        var borrowedAt = new DateTime(2026, 1, 1, 10, 0, 0, DateTimeKind.Utc);
        var loan = new Loan(1, "borrower-1", borrowedAt, 14);

        var result = loan.IsOverdue(borrowedAt.AddDays(15));

        Assert.True(result);
    }

    [Fact]
    public void IsOverdue_ReturnsFalse_WhenLoanHasNotPassedDueDate()
    {
        var borrowedAt = new DateTime(2026, 1, 1, 10, 0, 0, DateTimeKind.Utc);
        var loan = new Loan(1, "borrower-1", borrowedAt, 14);

        var result = loan.IsOverdue(borrowedAt.AddDays(14));

        Assert.False(result);
    }

    [Fact]
    public void IsOverdue_ReturnsFalse_WhenLoanWasReturned()
    {
        var borrowedAt = new DateTime(2026, 1, 1, 10, 0, 0, DateTimeKind.Utc);
        var loan = new Loan(1, "borrower-1", borrowedAt, 14);

        loan.Return(borrowedAt.AddDays(10));

        var result = loan.IsOverdue(borrowedAt.AddDays(20));

        Assert.False(result);
    }

    [Fact]
    public void Return_ThrowsDomainException_WhenLoanWasAlreadyReturned()
    {
        var borrowedAt = new DateTime(2026, 1, 1, 10, 0, 0, DateTimeKind.Utc);
        var loan = new Loan(1, "borrower-1", borrowedAt, 14);

        loan.Return(borrowedAt.AddDays(5));

        var exception = Assert.Throws<DomainException>(
            () => loan.Return(borrowedAt.AddDays(6)));

        Assert.Equal("Loan_AlreadyReturned", exception.Code);
    }
}
