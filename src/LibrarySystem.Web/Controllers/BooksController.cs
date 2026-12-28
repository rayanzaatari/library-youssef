
using System.Security.Claims;
using LibrarySystem.Application.Constants;
using LibrarySystem.Application.Interfaces.Services;
using LibrarySystem.Domain.Common;
using LibrarySystem.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.Localization;

namespace LibrarySystem.Web.Controllers;

[Authorize(Roles = AppRoles.Admin + "," + AppRoles.Librarian + "," + AppRoles.Borrower)]
public class BooksController : Controller
{
    private readonly IBookService _bookService;
    private readonly IAuthorService _authorService;
    private readonly ICategoryService _categoryService;
    private readonly IStockMovementService _stockMovementService;
    private readonly IStringLocalizer<SharedResource> _localizer;

    public BooksController(
        IBookService bookService,
        IAuthorService authorService,
        ICategoryService categoryService,
        IStockMovementService stockMovementService,
        IStringLocalizer<SharedResource> localizer)
    {
        _bookService = bookService;
        _authorService = authorService;
        _categoryService = categoryService;
        _stockMovementService = stockMovementService;
        _localizer = localizer;
    }

    public async Task<IActionResult> Index(
        string? searchTerm,
        int? categoryId,
        CancellationToken cancellationToken)
    {
        var books = await _bookService.SearchAsync(
            searchTerm, categoryId, cancellationToken);

        var model = books.Select(book => new BookListViewModel
        {
            Id = book.Id,
            Isbn = book.Isbn,
            Title = book.Title,
            AuthorName = book.Author?.FullName ?? string.Empty,
            CategoryName = book.Category?.Name ?? string.Empty,
            TotalCopies = book.TotalCopies,
            AvailableCopies = book.AvailableCopies
        }).ToList();

        ViewBag.SearchTerm = searchTerm;
        ViewBag.CategoryId = categoryId;
        ViewBag.Categories = new SelectList(
            await _categoryService.GetAllAsync(cancellationToken),
            "Id",
            "Name",
            categoryId);

        return View(model);
    }

    [Authorize(Roles = AppRoles.Admin + "," + AppRoles.Librarian)]
    public async Task<IActionResult> Create(CancellationToken cancellationToken)
    {
        var model = new BookViewModel();
        await LoadDropdownsAsync(model, cancellationToken);
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = AppRoles.Admin + "," + AppRoles.Librarian)]
    public async Task<IActionResult> Create(
        BookViewModel model,
        CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            await LoadDropdownsAsync(model, cancellationToken);
            return View(model);
        }

        try
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrWhiteSpace(userId))
                return Forbid();

            await _bookService.CreateAsync(
                model.Isbn,
                model.Title,
                model.AuthorId,
                model.CategoryId,
                model.OpeningStock,
                userId,
                cancellationToken);

            TempData["Success"] = _localizer["Book_CreatedSuccessfully"].Value;
            return RedirectToAction(nameof(Index));
        }
        catch (DomainException ex)
        {
            ModelState.AddModelError(string.Empty, _localizer[ex.Code].Value);
            await LoadDropdownsAsync(model, cancellationToken);
            return View(model);
        }
    }

    [Authorize(Roles = AppRoles.Admin + "," + AppRoles.Librarian)]
    public async Task<IActionResult> Edit(
        int id,
        CancellationToken cancellationToken)
    {
        var book = await _bookService.GetByIdAsync(id, cancellationToken);

        if (book is null)
            return NotFound();

        var model = new BookViewModel
        {
            Id = book.Id,
            Isbn = book.Isbn,
            Title = book.Title,
            AuthorId = book.AuthorId,
            CategoryId = book.CategoryId
        };

        await LoadDropdownsAsync(model, cancellationToken);
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = AppRoles.Admin + "," + AppRoles.Librarian)]
    public async Task<IActionResult> Edit(
        int id,
        BookViewModel model,
        CancellationToken cancellationToken)
    {
        if (id != model.Id)
            return BadRequest();

        ModelState.Remove(nameof(model.OpeningStock));

        if (!ModelState.IsValid)
        {
            await LoadDropdownsAsync(model, cancellationToken);
            return View(model);
        }

        try
        {
            await _bookService.UpdateAsync(
                id,
                model.Isbn,
                model.Title,
                model.AuthorId,
                model.CategoryId,
                cancellationToken);

            TempData["Success"] = _localizer["Book_UpdatedSuccessfully"].Value;
            return RedirectToAction(nameof(Index));
        }
        catch (DomainException ex)
        {
            ModelState.AddModelError(string.Empty, _localizer[ex.Code].Value);
            await LoadDropdownsAsync(model, cancellationToken);
            return View(model);
        }
    }

    [AllowAnonymous]
    public async Task<IActionResult> Details(
        int id,
        CancellationToken cancellationToken)
    {
        var book = await _bookService.GetByIdAsync(id, cancellationToken);

        if (book is null)
            return NotFound();

        var movements = await _stockMovementService.GetByBookIdAsync(
            id, cancellationToken);

        return View(new BookListViewModel
        {
            Id = book.Id,
            Isbn = book.Isbn,
            Title = book.Title,
            AuthorName = book.Author?.FullName ?? string.Empty,
            CategoryName = book.Category?.Name ?? string.Empty,
            TotalCopies = book.TotalCopies,
            AvailableCopies = book.AvailableCopies,
            StockMovements = movements.Select(movement => new StockMovementViewModel
            {
                Id = movement.Id,
                Quantity = movement.Quantity,
                Reason = movement.Reason,
                CreatedByUserId = movement.CreatedByUserId,
                CreatedAtUtc = movement.CreatedAtUtc
            }).ToList()
        });
    }

    [HttpGet]
    [Authorize(Roles = AppRoles.Admin + "," + AppRoles.Librarian)]
    [ActionName("Delete")]
    public async Task<IActionResult> ConfirmDelete(
        int id,
        CancellationToken cancellationToken)
    {
        var book = await _bookService.GetByIdAsync(id, cancellationToken);

        if (book is null)
            return NotFound();

        return View(new BookListViewModel
        {
            Id = book.Id,
            Isbn = book.Isbn,
            Title = book.Title,
            AuthorName = book.Author?.FullName ?? string.Empty,
            CategoryName = book.Category?.Name ?? string.Empty,
            TotalCopies = book.TotalCopies,
            AvailableCopies = book.AvailableCopies
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = AppRoles.Admin + "," + AppRoles.Librarian)]
    public async Task<IActionResult> Delete(
        int id,
        CancellationToken cancellationToken)
    {
        try
        {
            await _bookService.DeleteAsync(id, cancellationToken);
            TempData["Success"] = _localizer["Book_DeletedSuccessfully"].Value;
        }
        catch (DomainException ex)
        {
            TempData["Error"] = _localizer[ex.Code].Value;
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    [Authorize(Roles = AppRoles.Admin + "," + AppRoles.Librarian)]
    public async Task<IActionResult> AdjustStock(
        int id,
        CancellationToken cancellationToken)
    {
        var book = await _bookService.GetByIdAsync(id, cancellationToken);

        if (book is null)
            return NotFound();

        return View(new StockAdjustmentViewModel
        {
            BookId = book.Id,
            BookTitle = book.Title,
            IsAddition = true
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = AppRoles.Admin + "," + AppRoles.Librarian)]
    public async Task<IActionResult> AdjustStock(
        StockAdjustmentViewModel model,
        CancellationToken cancellationToken)
    {
        var book = await _bookService.GetByIdAsync(
            model.BookId, cancellationToken);

        if (book is null)
            return NotFound();

        model.BookTitle = book.Title;

        if (!ModelState.IsValid)
            return View(model);

        try
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrWhiteSpace(userId))
                return Forbid();

            var signedQuantity = model.IsAddition
                ? model.Quantity
                : -model.Quantity;

            await _stockMovementService.RecordAsync(
                model.BookId,
                signedQuantity,
                model.Reason,
                userId,
                cancellationToken);

            TempData["Success"] = _localizer["Stock_AdjustedSuccessfully"].Value;

            return RedirectToAction(
                nameof(Details), new { id = model.BookId });
        }
        catch (DomainException ex)
        {
            ModelState.AddModelError(string.Empty, _localizer[ex.Code].Value);
            return View(model);
        }
    }

    private async Task LoadDropdownsAsync(
        BookViewModel model,
        CancellationToken cancellationToken)
    {
        var authors = await _authorService.GetAllAsync(cancellationToken);
        var categories = await _categoryService.GetAllAsync(cancellationToken);

        model.Authors = authors.Select(author => new SelectListItem
        {
            Value = author.Id.ToString(),
            Text = author.FullName,
            Selected = author.Id == model.AuthorId
        }).ToList();

        model.Categories = categories.Select(category => new SelectListItem
        {
            Value = category.Id.ToString(),
            Text = category.Name,
            Selected = category.Id == model.CategoryId
        }).ToList();
    }
}
