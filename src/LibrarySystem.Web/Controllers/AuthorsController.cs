
using LibrarySystem.Application.Constants;
using LibrarySystem.Application.Interfaces.Services;
using LibrarySystem.Domain.Common;
using LibrarySystem.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;

namespace LibrarySystem.Web.Controllers;

[Authorize(Roles = AppRoles.Admin + "," + AppRoles.Librarian)]
public class AuthorsController : Controller
{
    private readonly IAuthorService _authorService;
    private readonly IStringLocalizer<SharedResource> _localizer;

    public AuthorsController(
        IAuthorService authorService,
        IStringLocalizer<SharedResource> localizer)
    {
        _authorService = authorService;
        _localizer = localizer;
    }

    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var authors = await _authorService.GetAllAsync(cancellationToken);

        var model = authors.Select(author => new AuthorViewModel
        {
            Id = author.Id,
            FullName = author.FullName
        }).ToList();

        return View(model);
    }

    public IActionResult Create()
    {
        return View(new AuthorViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        AuthorViewModel model,
        CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
            return View(model);

        try
        {
            await _authorService.CreateAsync(model.FullName, cancellationToken);
            TempData["Success"] = _localizer["Author_CreatedSuccessfully"].Value;
            return RedirectToAction(nameof(Index));
        }
        catch (DomainException ex)
        {
            ModelState.AddModelError(string.Empty, _localizer[ex.Code].Value);
            return View(model);
        }
    }

    public async Task<IActionResult> Edit(
        int id,
        CancellationToken cancellationToken)
    {
        var author = await _authorService.GetByIdAsync(id, cancellationToken);

        if (author is null)
            return NotFound();

        return View(new AuthorViewModel
        {
            Id = author.Id,
            FullName = author.FullName
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        int id,
        AuthorViewModel model,
        CancellationToken cancellationToken)
    {
        if (id != model.Id)
            return BadRequest();

        if (!ModelState.IsValid)
            return View(model);

        try
        {
            await _authorService.UpdateAsync(id, model.FullName, cancellationToken);
            TempData["Success"] = _localizer["Author_UpdatedSuccessfully"].Value;
            return RedirectToAction(nameof(Index));
        }
        catch (DomainException ex)
        {
            ModelState.AddModelError(string.Empty, _localizer[ex.Code].Value);
            return View(model);
        }
    }

    [HttpGet]
    [ActionName("Delete")]
    public async Task<IActionResult> ConfirmDelete(
        int id,
        CancellationToken cancellationToken)
    {
        var author = await _authorService.GetByIdAsync(id, cancellationToken);

        if (author is null)
            return NotFound();

        return View(new AuthorViewModel
        {
            Id = author.Id,
            FullName = author.FullName
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(
        int id,
        CancellationToken cancellationToken)
    {
        try
        {
            await _authorService.DeleteAsync(id, cancellationToken);
            TempData["Success"] = _localizer["Author_DeletedSuccessfully"].Value;
        }
        catch (DomainException ex)
        {
            TempData["Error"] = _localizer[ex.Code].Value;
        }

        return RedirectToAction(nameof(Index));
    }
}
