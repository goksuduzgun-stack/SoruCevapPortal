using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SoruCevapPortal.Models;
using SoruCevapPortal.ViewModels;

namespace SoruCevapPortal.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public class RolesController : Controller
{
    private readonly RoleManager<IdentityRole> _roleManager;
    private readonly UserManager<AppUser> _userManager;

    public RolesController(RoleManager<IdentityRole> roleManager, UserManager<AppUser> userManager)
    {
        _roleManager = roleManager;
        _userManager = userManager;
    }

    public async Task<IActionResult> Index()
    {
        return View(await BuildModelAsync(string.Empty));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(AdminRoleManagementViewModel model)
    {
        if (!ModelState.IsValid)
            return View(nameof(Index), await BuildModelAsync(model.NewRoleName));

        var roleName = model.NewRoleName.Trim();
        if (await _roleManager.RoleExistsAsync(roleName))
        {
            ModelState.AddModelError(nameof(model.NewRoleName), "Bu rol zaten mevcut.");
            return View(nameof(Index), await BuildModelAsync(model.NewRoleName));
        }

        var result = await _roleManager.CreateAsync(new IdentityRole(roleName));
        if (!result.Succeeded)
        {
            foreach (var error in result.Errors)
                ModelState.AddModelError(string.Empty, error.Description);
            return View(nameof(Index), await BuildModelAsync(model.NewRoleName));
        }

        TempData["StatusMessage"] = $"'{roleName}' rolü oluşturuldu.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(string id)
    {
        var role = await _roleManager.FindByIdAsync(id);
        if (role == null) return NotFound();

        if (string.Equals(role.Name, "Admin", StringComparison.OrdinalIgnoreCase) ||
            string.Equals(role.Name, "User", StringComparison.OrdinalIgnoreCase))
        {
            TempData["ErrorMessage"] = "Temel sistem rolleri (Admin, User) silinemez.";
            return RedirectToAction(nameof(Index));
        }

        var usersInRole = await _userManager.GetUsersInRoleAsync(role.Name!);
        if (usersInRole.Count > 0)
        {
            TempData["ErrorMessage"] = "Bu role atanmış kullanıcılar olduğu için rol silinemedi.";
            return RedirectToAction(nameof(Index));
        }

        await _roleManager.DeleteAsync(role);
        TempData["StatusMessage"] = "Rol silindi.";
        return RedirectToAction(nameof(Index));
    }

    private async Task<AdminRoleManagementViewModel> BuildModelAsync(string newRoleName)
    {
        var roles = await _roleManager.Roles.OrderBy(r => r.Name).ToListAsync();
        var items = new List<AdminRoleItemViewModel>();
        foreach (var role in roles)
        {
            var users = await _userManager.GetUsersInRoleAsync(role.Name!);
            items.Add(new AdminRoleItemViewModel
            {
                Id = role.Id,
                Name = role.Name ?? string.Empty,
                UserCount = users.Count
            });
        }

        return new AdminRoleManagementViewModel
        {
            NewRoleName = newRoleName,
            Roles = items
        };
    }
}
