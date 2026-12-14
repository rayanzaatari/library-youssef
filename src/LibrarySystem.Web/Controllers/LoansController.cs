
using LibrarySystem.Application.Constants;
using LibrarySystem.Application.Interfaces.Services;
using LibrarySystem.Domain.Common;
using LibrarySystem.Infrastructure.Identity;
using LibrarySystem.Web;
using LibrarySystem.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;

namespace LibrarySystem.Web.Controllers;

[Authorize]
public class LoansController : Controller
{
    private readonly ILoanService _loanService;
    private readonly IBookService _bookService;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IStringLocalizer<SharedResource> _localizer;
    private readonly ILogger<LoansController> _logger;

    public LoansController(
        ILoanService loanService,
        IBookService bookService,
        UserManager<ApplicationUser> userManager,
        IStringLocalizer<SharedResource> localizer,
        ILogger<LoansController> logger)
    {
        _loanService = loanService;
        _bookService = bookService;
        _userManager = userManager;
        _localizer = localizer;
        _logger = logger;
    }

    [Authorize(Roles = AppRoles.Admin + "," + AppRoles.Librarian)]
    public async Task<IActionResult> Index(
        CancellationToken cancellationToken)
    {
        var loans = await _loanService.GetAllAsync(cancellationToken);

        var borrowerIds = loans
            .Select(loan => loan.BorrowerId)
            .Distinct()
            .ToList();

        var borrowerNames = await _userManager.Users
            .Where(user => borrowerIds.Contains(user.Id))
            .ToDictionaryAsync(
                user => user.Id,
                user => user.FullName,
                cancellationToken);

        var model = loans.Select(loan => new LoanListViewModel
        {
            Id = loan.Id,
            BorrowerName = borrowerNames.GetValueOrDefault(
                loan.BorrowerId, loan.BorrowerId),
            BookTitle = loan.Book?.Title ?? string.Empty,
            BorrowedAtUtc = loan.BorrowedAtUtc,
            DueAtUtc = loan.DueAtUtc,
            ReturnedAtUtc = loan.ReturnedAtUtc
        }).ToList();

        return View(model);
    }

    [Authorize(Roles = AppRoles.Borrower)]
    public async Task<IActionResult> MyLoans(
        CancellationToken cancellationToken)
    {
        var borrowerId = _userManager.GetUserId(User);

        if (string.IsNullOrWhiteSpace(borrowerId))
        {
            return Challenge();
        }

        var loans = await _loanService.GetByBorrowerIdAsync(
            borrowerId,
            cancellationToken);

        var model = loans.Select(loan => new LoanListViewModel
        {
            Id = loan.Id,
            BorrowerName = User.Identity?.Name ?? string.Empty,
            BookTitle = loan.Book?.Title ?? string.Empty,
            BorrowedAtUtc = loan.BorrowedAtUtc,
            DueAtUtc = loan.DueAtUtc,
            ReturnedAtUtc = loan.ReturnedAtUtc
        }).ToList();

        return View(model);
    }

    [Authorize(Roles = AppRoles.Admin + "," + AppRoles.Librarian)]
    [HttpGet]
    public async Task<IActionResult> Overdue(CancellationToken cancellationToken)
    {
        var loans = await _loanService.GetOverdueAsync(cancellationToken);

        var borrowerIds = loans.Select(loan => loan.BorrowerId).Distinct().ToList();

        var borrowerNames = await _userManager.Users
            .Where(user => borrowerIds.Contains(user.Id))
            .ToDictionaryAsync(user => user.Id, user => user.FullName, cancellationToken);

        var model = loans.Select(loan => new LoanListViewModel
        {
            Id = loan.Id,
            BorrowerName = borrowerNames.GetValueOrDefault(loan.BorrowerId, loan.BorrowerId),
            BookTitle = loan.Book?.Title ?? string.Empty,
            BorrowedAtUtc = loan.BorrowedAtUtc,
            DueAtUtc = loan.DueAtUtc,
            ReturnedAtUtc = loan.ReturnedAtUtc,
            IsOverdue = true
        }).ToList();

        return View(model);
    }
    [HttpGet]
    public async Task<IActionResult> Create(
        CancellationToken cancellationToken)
    {
        var model = new LoanCreateViewModel();
        await LoadDropdownsAsync(model, cancellationToken);
        return View(model);
    }

    [Authorize(Roles = AppRoles.Admin + "," + AppRoles.Librarian)]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        LoanCreateViewModel model,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(model.BorrowerId))
        {
            ModelState.AddModelError(
                nameof(model.BorrowerId),
                _localizer["Loan_BorrowerRequired"].Value);
        }

        if (model.BookId <= 0)
        {
            ModelState.AddModelError(
                nameof(model.BookId),
                _localizer["Loan_BookRequired"].Value);
        }

        if (ModelState.IsValid)
        {
            var borrower = await _userManager.FindByIdAsync(
                model.BorrowerId);

            if (borrower is null ||
                !borrower.IsActive ||
                !await _userManager.IsInRoleAsync(
                    borrower, AppRoles.Borrower))
            {
                ModelState.AddModelError(
                    string.Empty,
                    _localizer["Loan_BorrowerUnavailable"].Value);
            }
            else
            {
                try
                {
                    await _loanService.BorrowAsync(
                        model.BookId,
                        model.BorrowerId,
                        cancellationToken);

                    TempData["Success"] = "Loan_IssuedSuccessfully";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException ex)
                {
                    _logger.LogWarning(ex,
                        "A concurrency conflict occurred while issuing a loan for book {BookId}.", model.BookId);
                    ModelState.AddModelError(
                        string.Empty,
                        _localizer["Loan_ConcurrencyConflict"].Value);
                }
                catch (DomainException ex)
                {
                    ModelState.AddModelError(
                        string.Empty,
                        _localizer[ex.Code].Value);
                }
            }
        }

        await LoadDropdownsAsync(model, cancellationToken);
        return View(model);
    }

    [Authorize(Roles = AppRoles.Admin + "," + AppRoles.Librarian)]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Return(
        int id,
        CancellationToken cancellationToken)
    {
        try
        {
            await _loanService.ReturnAsync(id, cancellationToken);
            TempData["Success"] = "Loan_ReturnedSuccessfully";
        }
        catch (DbUpdateConcurrencyException ex)
        {
            _logger.LogWarning(ex,
                "A concurrency conflict occurred while returning loan {LoanId}.", id);
            TempData["Error"] = _localizer["Loan_ConcurrencyConflict"].Value;
        }
        catch (DomainException ex)
        {
            TempData["Error"] = _localizer[ex.Code].Value;
        }

        return RedirectToAction(nameof(Index));
    }

    private async Task LoadDropdownsAsync(
        LoanCreateViewModel model,
        CancellationToken cancellationToken)
    {
        var borrowers = await _userManager.GetUsersInRoleAsync(
            AppRoles.Borrower);

        model.Borrowers = borrowers
            .Where(user => user.IsActive)
            .OrderBy(user => user.FullName)
            .Select(user => new SelectListItem
            {
                Value = user.Id,
                Text = string.IsNullOrWhiteSpace(user.FullName)
                    ? user.Email ?? user.Id
                    : user.FullName + " (" + user.Email + ")",
                Selected = user.Id == model.BorrowerId
            })
            .ToList();

        var books = await _bookService.GetAllAsync(cancellationToken);

        model.Books = books
            .Where(book => book.AvailableCopies > 0)
            .OrderBy(book => book.Title)
            .Select(book => new SelectListItem
            {
                Value = book.Id.ToString(),
                Text = book.Title + " (" +
                    book.AvailableCopies + " available)",
                Selected = book.Id == model.BookId
            })
            .ToList();
    }
}



