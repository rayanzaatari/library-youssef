
using LibrarySystem.Application.Constants;
using LibrarySystem.Application.Interfaces.Services;
using LibrarySystem.Domain.Common;
using LibrarySystem.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;

namespace LibrarySystem.Web.Controllers;

[Authorize(Roles = AppRoles.Admin + "," + AppRoles.Librarian)]
public class CategoriesController : Controller
{
    private readonly ICategoryService _categoryService;
    private readonly IStringLocalizer<SharedResource> _localizer;

    public CategoriesController(
        ICategoryService categoryService,
        IStringLocalizer<SharedResource> localizer)
    {
        _categoryService = categoryService;
        _localizer = localizer;
    }

    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var categories = await _categoryService.GetAllAsync(cancellationToken);

        var model = categories.Select(category => new CategoryViewModel
        {
            Id = category.Id,
            Name = category.Name
        }).ToList();

        return View(model);
    }

    public IActionResult Create()
    {
        return View(new CategoryViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        CategoryViewModel model,
        CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
            return View(model);

        try
        {
            await _categoryService.CreateAsync(model.Name, cancellationToken);
            TempData["Success"] = _localizer["Category_CreatedSuccessfully"].Value;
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
        var category = await _categoryService.GetByIdAsync(id, cancellationToken);

        if (category is null)
            return NotFound();

        return View(new CategoryViewModel
        {
            Id = category.Id,
            Name = category.Name
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        int id,
        CategoryViewModel model,
        CancellationToken cancellationToken)
    {
        if (id != model.Id)
            return BadRequest();

        if (!ModelState.IsValid)
            return View(model);

        try
        {
            await _categoryService.UpdateAsync(id, model.Name, cancellationToken);
            TempData["Success"] = _localizer["Category_UpdatedSuccessfully"].Value;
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
        var category = await _categoryService.GetByIdAsync(id, cancellationToken);

        if (category is null)
            return NotFound();

        return View(new CategoryViewModel
        {
            Id = category.Id,
            Name = category.Name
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
            await _categoryService.DeleteAsync(id, cancellationToken);
            TempData["Success"] = _localizer["Category_DeletedSuccessfully"].Value;
        }
        catch (DomainException ex)
        {
            TempData["Error"] = _localizer[ex.Code].Value;
        }

        return RedirectToAction(nameof(Index));
    }
}
