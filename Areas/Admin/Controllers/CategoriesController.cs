using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SoruCevapPortal.Models;
using SoruCevapPortal.Repositories;
using SoruCevapPortal.ViewModels;

namespace SoruCevapPortal.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize]
public class CategoriesController : Controller
{
    private readonly Repository _repository;

    public CategoriesController(Repository repository)
    {
        _repository = repository;
    }

    public IActionResult Index()
    {
        return View(BuildCategoryManagement(string.Empty));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Add(AdminCategoryManagementViewModel model)
    {
        if (!ModelState.IsValid)
            return View(nameof(Index), BuildCategoryManagement(model.NewCategoryName));

        var categories = _repository.GetCategories();
        if (categories.Any(category =>
            string.Equals(category.Name, model.NewCategoryName.Trim(), StringComparison.OrdinalIgnoreCase)))
        {
            ModelState.AddModelError(nameof(model.NewCategoryName), "Bu kategori zaten var.");
            return View(nameof(Index), BuildCategoryManagement(model.NewCategoryName));
        }

        _repository.AddCategory(new Category { Name = model.NewCategoryName.Trim() });
        TempData["StatusMessage"] = "Kategori eklendi.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Delete(int id)
    {
        var category = _repository.GetCategoryById(id);
        if (category == null)
            return NotFound();

        var questions = _repository.GetQuestions();
        if (questions.Any(question => question.CategoryId == id))
        {
            TempData["ErrorMessage"] = "Bu kategoride soru olduğu için kategori silinemedi.";
            return RedirectToAction(nameof(Index));
        }

        _repository.DeleteCategory(id);
        TempData["StatusMessage"] = "Kategori silindi.";
        return RedirectToAction(nameof(Index));
    }

    private AdminCategoryManagementViewModel BuildCategoryManagement(string newCategoryName)
    {
        var categories = _repository.GetCategories();
        var questions = _repository.GetQuestions();
        return new AdminCategoryManagementViewModel
        {
            NewCategoryName = newCategoryName,
            Categories = categories
                .OrderBy(category => category.Name)
                .Select(category => new AdminCategoryItemViewModel
                {
                    Id = category.Id,
                    Name = category.Name,
                    QuestionCount = questions.Count(question => question.CategoryId == category.Id)
                }).ToList()
        };
    }
}
