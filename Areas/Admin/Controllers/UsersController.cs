using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SoruCevapPortal.Models;
using SoruCevapPortal.ViewModels;

namespace SoruCevapPortal.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public class UsersController : Controller
{
    private readonly UserManager<AppUser> _userManager;
    private readonly RoleManager<IdentityRole> _roleManager;

    public UsersController(UserManager<AppUser> userManager, RoleManager<IdentityRole> roleManager)
    {
        _userManager = userManager;
        _roleManager = roleManager;
    }

    public async Task<IActionResult> Index()
    {
        var users = await _userManager.Users.OrderByDescending(u => u.CreatedAt).ToListAsync();
        var model = new List<AdminUserListItemViewModel>();
        foreach (var user in users)
        {
            var roles = await _userManager.GetRolesAsync(user);
            model.Add(new AdminUserListItemViewModel
            {
                Id = user.Id,
                FullName = user.FullName,
                UserName = user.UserName ?? string.Empty,
                Email = user.Email ?? string.Empty,
                Roles = roles.ToList(),
                CreatedAt = user.CreatedAt
            });
        }
        return View(model);
    }

    public async Task<IActionResult> ManageRoles(string id)
    {
        var user = await _userManager.FindByIdAsync(id);
        if (user == null) return NotFound();

        var allRoles = await _roleManager.Roles.OrderBy(r => r.Name).ToListAsync();
        var userRoles = await _userManager.GetRolesAsync(user);

        return View(new AdminUserRolesViewModel
        {
            UserId = user.Id,
            FullName = user.FullName,
            UserName = user.UserName ?? string.Empty,
            Roles = allRoles.Select(r => new RoleAssignmentItem
            {
                RoleName = r.Name ?? string.Empty,
                Selected = userRoles.Contains(r.Name ?? string.Empty)
            }).ToList()
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ManageRoles(AdminUserRolesViewModel model)
    {
        var user = await _userManager.FindByIdAsync(model.UserId);
        if (user == null) return NotFound();

        var currentRoles = await _userManager.GetRolesAsync(user);
        var selectedRoles = model.Roles.Where(r => r.Selected).Select(r => r.RoleName).ToList();

        var currentUserId = _userManager.GetUserId(User);
        if (user.Id == currentUserId && !selectedRoles.Contains("Admin"))
        {
            TempData["ErrorMessage"] = "Kendi Admin yetkinizi kaldıramazsınız.";
            return RedirectToAction(nameof(ManageRoles), new { id = user.Id });
        }

        await _userManager.RemoveFromRolesAsync(user, currentRoles);
        if (selectedRoles.Count > 0)
        {
            await _userManager.AddToRolesAsync(user, selectedRoles);
        }

        TempData["StatusMessage"] = $"{user.UserName} kullanıcısının rolleri güncellendi.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(string id)
    {
        var user = await _userManager.FindByIdAsync(id);
        if (user == null) return NotFound();

        if (user.Id == _userManager.GetUserId(User))
        {
            TempData["ErrorMessage"] = "Aktif oturumdaki kendi hesabınızı silemezsiniz.";
            return RedirectToAction(nameof(Index));
        }

        await _userManager.DeleteAsync(user);
        TempData["StatusMessage"] = "Kullanıcı silindi.";
        return RedirectToAction(nameof(Index));
    }
}
