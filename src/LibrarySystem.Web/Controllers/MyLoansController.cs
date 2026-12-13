using LibrarySystem.Application.Constants;
using LibrarySystem.Application.Interfaces.Services;
using LibrarySystem.Infrastructure.Identity;
using LibrarySystem.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace LibrarySystem.Web.Controllers;

[Authorize(Roles = AppRoles.Borrower)]
public class MyLoansController : Controller
{
    private readonly ILoanService _loanService;
    private readonly UserManager<ApplicationUser> _userManager;

    public MyLoansController(
        ILoanService loanService,
        UserManager<ApplicationUser> userManager)
    {
        _loanService = loanService;
        _userManager = userManager;
    }

    public async Task<IActionResult> Index(
        CancellationToken cancellationToken)
    {
        var borrowerId = _userManager.GetUserId(User);

        if (string.IsNullOrWhiteSpace(borrowerId))
        {
            return Forbid();
        }

        var loans = await _loanService.GetByBorrowerIdAsync(
            borrowerId,
            cancellationToken);

        var model = loans.Select(loan => new LoanListViewModel
        {
            Id = loan.Id,
            BorrowerName = string.Empty,
            BookTitle = loan.Book?.Title ?? string.Empty,
            BorrowedAtUtc = loan.BorrowedAtUtc,
            DueAtUtc = loan.DueAtUtc,
            ReturnedAtUtc = loan.ReturnedAtUtc
        }).ToList();

        return View(model);
    }
}
