using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using SoruCevapPortal.Models;
using SoruCevapPortal.Repositories;

namespace SoruCevapPortal.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public class QuestionsController : Controller
{
    private readonly IQuestionRepository _questionRepository;
    private readonly ICategoryRepository _categoryRepository;
    private readonly UserManager<AppUser> _userManager;

    public QuestionsController(
        IQuestionRepository questionRepository,
        ICategoryRepository categoryRepository,
        UserManager<AppUser> userManager)
    {
        _questionRepository = questionRepository;
        _categoryRepository = categoryRepository;
        _userManager = userManager;
    }

    public async Task<IActionResult> Index(string? search, int? categoryId)
    {
        var categories = await _categoryRepository.GetAllAsync();
        ViewBag.Categories = new SelectList(categories, "Id", "Name", categoryId);
        ViewBag.Search = search;
        ViewBag.CategoryId = categoryId;

        var questions = await _questionRepository.SearchAsync(search, categoryId);
        return View(questions);
    }

    [HttpGet]
    public async Task<IActionResult> Search(string? term, int? categoryId)
    {
        var questions = await _questionRepository.SearchAsync(term, categoryId);
        return Json(questions.Select(q => new
        {
            q.Id,
            q.Title,
            CategoryName = q.Category?.Name ?? "—",
            AnswerCount = q.Answers.Count,
            q.CreatedAt
        }));
    }

    public async Task<IActionResult> Add()
    {
        var categories = await _categoryRepository.GetAllAsync();
        ViewBag.Categories = new SelectList(categories, "Id", "Name");
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Add(Question model)
    {
        if (!ModelState.IsValid)
        {
            var categories = await _categoryRepository.GetAllAsync();
            ViewBag.Categories = new SelectList(categories, "Id", "Name", model.CategoryId);
            return View(model);
        }

        model.UserId = _userManager.GetUserId(User);
        await _questionRepository.AddAsync(model);
        TempData["StatusMessage"] = "Soru başarıyla eklendi.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Update(int id)
    {
        var question = await _questionRepository.GetByIdAsync(id);
        if (question == null) return NotFound();

        var categories = await _categoryRepository.GetAllAsync();
        ViewBag.Categories = new SelectList(categories, "Id", "Name", question.CategoryId);
        return View(question);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Update(Question model)
    {
        if (!ModelState.IsValid)
        {
            var categories = await _categoryRepository.GetAllAsync();
            ViewBag.Categories = new SelectList(categories, "Id", "Name", model.CategoryId);
            return View(model);
        }

        if (!await _questionRepository.UpdateAsync(model))
            return NotFound();

        TempData["StatusMessage"] = "Soru başarıyla güncellendi.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        var question = await _questionRepository.GetByIdAsync(id);
        if (question == null) return NotFound();

        return View(question);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(Question model)
    {
        await _questionRepository.DeleteAsync(model.Id);
        TempData["StatusMessage"] = "Soru silindi.";
        return RedirectToAction(nameof(Index));
    }
}
