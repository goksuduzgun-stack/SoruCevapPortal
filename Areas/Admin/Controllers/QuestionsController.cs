using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using SoruCevapPortal.Models;
using SoruCevapPortal.Repositories;
using SoruCevapPortal.ViewModels;

namespace SoruCevapPortal.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize]
public class QuestionsController : Controller
{
    private readonly QuestionRepository _questionRepository;
    private readonly IRepository<Category> _categoryRepository;

    public QuestionsController(
        QuestionRepository questionRepository,
        IRepository<Category> categoryRepository)
    {
        _questionRepository = questionRepository;
        _categoryRepository = categoryRepository;
    }

    public async Task<IActionResult> Index(string? search, int? categoryId)
    {
        ViewBag.Search = search;
        ViewBag.CategoryId = categoryId;
        ViewBag.Categories = await GetCategoriesAsync(categoryId);
        return View(await _questionRepository.SearchAsync(search, categoryId));
    }

    [HttpGet]
    public async Task<IActionResult> Search(string? term, int? categoryId)
    {
        var questions = await _questionRepository.SearchAsync(term, categoryId);
        return Json(questions.Select(question => new
        {
            question.Id,
            question.Title,
            CategoryName = question.Category?.Name ?? "—",
            AnswerCount = question.Answers.Count,
            question.CreatedAt
        }));
    }

    public async Task<IActionResult> Add()
    {
        var model = new QuestionFormViewModel();
        await FillCategoriesAsync(model);
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Add(QuestionFormViewModel model)
    {
        if (model.CategoryId > 0 && !await CategoryExistsAsync(model.CategoryId))
            ModelState.AddModelError(nameof(model.CategoryId), "Bir kategori seçin.");

        if (!ModelState.IsValid)
        {
            await FillCategoriesAsync(model);
            return View(model);
        }

        var question = new Question
        {
            Title = model.Title.Trim(),
            Content = model.Content.Trim(),
            CategoryId = model.CategoryId,
            CreatedAt = DateTime.UtcNow
        };
        await _questionRepository.AddAsync(question);
        TempData["StatusMessage"] = "Soru eklendi.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Update(int id)
    {
        var question = await _questionRepository.GetByIdAsync(id);
        if (question == null)
            return NotFound();

        var model = new QuestionFormViewModel
        {
            Id = question.Id,
            Title = question.Title,
            Content = question.Content,
            CategoryId = question.CategoryId
        };
        await FillCategoriesAsync(model);
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Update(int id, QuestionFormViewModel model)
    {
        model.Id = id;

        if (model.CategoryId > 0 && !await CategoryExistsAsync(model.CategoryId))
            ModelState.AddModelError(nameof(model.CategoryId), "Bir kategori seçin.");

        if (!ModelState.IsValid)
        {
            await FillCategoriesAsync(model);
            return View(model);
        }

        var question = new Question
        {
            Id = id,
            Title = model.Title.Trim(),
            Content = model.Content.Trim(),
            CategoryId = model.CategoryId
        };
        if (!await _questionRepository.UpdateAsync(question))
            return NotFound();

        TempData["StatusMessage"] = "Soru güncellendi.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        var question = await _questionRepository.GetByIdAsync(id);
        if (question == null)
            return NotFound();

        return View(question);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        if (!await _questionRepository.DeleteAsync(id))
            return NotFound();

        TempData["StatusMessage"] = "Soru ve ilişkili cevapları silindi.";
        return RedirectToAction(nameof(Index));
    }

    private async Task<bool> CategoryExistsAsync(int id) =>
        await _categoryRepository.GetByIdAsync(id) != null;

    private async Task FillCategoriesAsync(QuestionFormViewModel model)
    {
        var categories = await _categoryRepository.GetAllAsync();
        model.Categories = categories
            .OrderBy(category => category.Name)
            .Select(category => new SelectListItem(category.Name, category.Id.ToString()))
            .ToList();
    }

    private async Task<SelectList> GetCategoriesAsync(int? selectedId = null)
    {
        var categories = await _categoryRepository.GetAllAsync();
        return new SelectList(categories.OrderBy(category => category.Name), "Id", "Name", selectedId);
    }
}
