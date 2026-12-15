using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SoruCevapPortal.Models;
using SoruCevapPortal.Repositories;
using SoruCevapPortal.ViewModels;

namespace SoruCevapPortal.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public class CategoriesController : Controller
{
    private readonly ICategoryRepository _categoryRepository;

    public CategoriesController(ICategoryRepository categoryRepository)
    {
        _categoryRepository = categoryRepository;
    }

    public async Task<IActionResult> Index()
    {
        return View(await BuildCategoryManagementAsync(string.Empty));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Add(AdminCategoryManagementViewModel model)
    {
        if (!ModelState.IsValid)
            return View(nameof(Index), await BuildCategoryManagementAsync(model.NewCategoryName));

        if (await _categoryRepository.ExistsByNameAsync(model.NewCategoryName))
        {
            ModelState.AddModelError(nameof(model.NewCategoryName), "Bu kategori zaten var.");
            return View(nameof(Index), await BuildCategoryManagementAsync(model.NewCategoryName));
        }

        await _categoryRepository.AddAsync(new Category { Name = model.NewCategoryName.Trim() });
        TempData["StatusMessage"] = "Kategori eklendi.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Update(int id, string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            TempData["ErrorMessage"] = "Kategori adı boş olamaz.";
            return RedirectToAction(nameof(Index));
        }

        if (await _categoryRepository.ExistsByNameAsync(name, id))
        {
            TempData["ErrorMessage"] = "Bu isimde başka bir kategori zaten var.";
            return RedirectToAction(nameof(Index));
        }

        if (!await _categoryRepository.UpdateAsync(new Category { Id = id, Name = name }))
            return NotFound();

        TempData["StatusMessage"] = "Kategori güncellendi.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        if (await _categoryRepository.GetByIdAsync(id) == null)
            return NotFound();

        if (await _categoryRepository.HasQuestionsAsync(id))
        {
            TempData["ErrorMessage"] = "Bu kategoride soru olduğu için kategori silinemedi.";
            return RedirectToAction(nameof(Index));
        }

        await _categoryRepository.DeleteAsync(id);
        TempData["StatusMessage"] = "Kategori silindi.";
        return RedirectToAction(nameof(Index));
    }

    private async Task<AdminCategoryManagementViewModel> BuildCategoryManagementAsync(string newCategoryName)
    {
        var categories = await _categoryRepository.GetAllAsync();
        return new AdminCategoryManagementViewModel
        {
            NewCategoryName = newCategoryName,
            Categories = categories.Select(c => new AdminCategoryItemViewModel
            {
                Id = c.Id,
                Name = c.Name,
                QuestionCount = c.Questions.Count
            }).ToList()
        };
    }
}
