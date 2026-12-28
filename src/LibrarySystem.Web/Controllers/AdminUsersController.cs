using LibrarySystem.Application.Constants;
using LibrarySystem.Infrastructure.Identity;
using LibrarySystem.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;

namespace LibrarySystem.Web.Controllers;

[Authorize(Roles = AppRoles.Admin)]
public class AdminUsersController : Controller
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IStringLocalizer<SharedResource> _localizer;

    public AdminUsersController(
        UserManager<ApplicationUser> userManager,
        IStringLocalizer<SharedResource> localizer)
    {
        _userManager = userManager;
        _localizer = localizer;
    }

    public async Task<IActionResult> Index()
    {
        var users = await _userManager.Users.ToListAsync();
        var currentUserId = _userManager.GetUserId(User);
        var model = new List<AdminUserListItemViewModel>();

        foreach (var user in users)
        {
            var roles = await _userManager.GetRolesAsync(user);

            model.Add(new AdminUserListItemViewModel
            {
                Id = user.Id,
                FullName = user.FullName,
                Email = user.Email ?? string.Empty,
                Role = string.Join(", ", roles),
                IsActive = user.IsActive,
                IsCurrentUser = user.Id == currentUserId
            });
        }

        return View(model);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View(new CreateLibrarianViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateLibrarianViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var user = new ApplicationUser
        {
            FullName = model.FullName,
            Email = model.Email,
            UserName = model.Email,
            IsActive = true,
            EmailConfirmed = true
        };

        var createResult = await _userManager.CreateAsync(user, model.Password);

        if (!createResult.Succeeded)
        {
            foreach (var error in createResult.Errors)
            {
                ModelState.AddModelError(string.Empty, _localizer["Identity_" + error.Code].ResourceNotFound ? error.Description : _localizer["Identity_" + error.Code].Value);
            }

            return View(model);
        }

        var roleResult = await _userManager.AddToRoleAsync(user, AppRoles.Librarian);

        if (!roleResult.Succeeded)
        {
            await _userManager.DeleteAsync(user);

            foreach (var error in roleResult.Errors)
            {
                ModelState.AddModelError(string.Empty, _localizer["Identity_" + error.Code].ResourceNotFound ? error.Description : _localizer["Identity_" + error.Code].Value);
            }

            return View(model);
        }

        TempData["AdminUsersMessage"] = _localizer["AdminUsers_LibrarianCreated"].Value;
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ChangeRole(ChangeUserRoleViewModel model)
    {
        if (!ModelState.IsValid ||
            !new[] { AppRoles.Admin, AppRoles.Librarian, AppRoles.Borrower }
                .Contains(model.Role))
        {
            return BadRequest();
        }

        var user = await _userManager.FindByIdAsync(model.UserId);

        if (user == null)
        {
            return NotFound();
        }

        var currentUserId = _userManager.GetUserId(User);
        var existingRoles = await _userManager.GetRolesAsync(user);

        if (user.Id == currentUserId &&
            !string.Equals(model.Role, AppRoles.Admin, StringComparison.Ordinal))
        {
            TempData["AdminUsersError"] = _localizer["AdminUsers_CannotRemoveOwnAdmin"].Value;
            return RedirectToAction(nameof(Index));
        }

        var removeResult = await _userManager.RemoveFromRolesAsync(user, existingRoles);

        if (!removeResult.Succeeded)
        {
            TempData["AdminUsersError"] = _localizer["AdminUsers_RoleUpdateFailed"].Value;
            return RedirectToAction(nameof(Index));
        }

        var addResult = await _userManager.AddToRoleAsync(user, model.Role);

        if (!addResult.Succeeded)
        {
            await _userManager.AddToRolesAsync(user, existingRoles);
            TempData["AdminUsersError"] = _localizer["AdminUsers_RoleUpdateFailed"].Value;
            return RedirectToAction(nameof(Index));
        }

        TempData["AdminUsersMessage"] = _localizer["AdminUsers_RoleUpdated"].Value;
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Deactivate(string id)
    {
        var user = await _userManager.FindByIdAsync(id);

        if (user == null)
        {
            return NotFound();
        }

        var currentUserId = _userManager.GetUserId(User);

        if (user.Id == currentUserId)
        {
            TempData["AdminUsersError"] = _localizer["AdminUsers_CannotDeactivateSelf"].Value;
            return RedirectToAction(nameof(Index));
        }

        user.IsActive = false;

        var result = await _userManager.UpdateAsync(user);

        TempData[result.Succeeded ? "AdminUsersMessage" : "AdminUsersError"] =
            result.Succeeded
                ? _localizer["AdminUsers_DeactivateSuccess"].Value
                : _localizer["AdminUsers_DeactivateFailed"].Value;

        return RedirectToAction(nameof(Index));
    }
}