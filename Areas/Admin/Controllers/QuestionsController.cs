using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using SoruCevapPortal.Models;
using SoruCevapPortal.Repositories;

namespace SoruCevapPortal.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize]
public class QuestionsController : Controller
{
    private readonly QuestionRepository _questionRepository;
    private readonly IRepository<Category> _categoryRepository;

    public QuestionsController(QuestionRepository questionRepository, IRepository<Category> categoryRepository)
    {
        _questionRepository = questionRepository;
        _categoryRepository = categoryRepository;
    }

    public async Task<IActionResult> Index(string? search, int? categoryId)
    {
        var categories = await _categoryRepository.GetAllAsync();
        ViewBag.Categories = new SelectList(categories, "Id", "Name", categoryId);
        ViewBag.Search = search;
        ViewBag.CategoryId = categoryId;

        var questions = _questionRepository.Search(search, categoryId);
        return View(questions);
    }

    [HttpGet]
    public IActionResult Search(string? term, int? categoryId)
    {
        var questions = _questionRepository.Search(term, categoryId);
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

        _questionRepository.Add(model);
        TempData["StatusMessage"] = "Soru başarıyla eklendi.";
        return RedirectToAction("Index");
    }

    public async Task<IActionResult> Update(int id)
    {
        var question = _questionRepository.GetById(id);
        if (question == null)
        {
            return NotFound();
        }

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

        _questionRepository.Update(model);
        TempData["StatusMessage"] = "Soru başarıyla güncellendi.";
        return RedirectToAction("Index");
    }

    public IActionResult Delete(int id)
    {
        var question = _questionRepository.GetById(id);
        if (question == null)
        {
            return NotFound();
        }
        return View(question);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Delete(Question model)
    {
        _questionRepository.Delete(model.Id);
        TempData["StatusMessage"] = "Soru silindi.";
        return RedirectToAction("Index");
    }
}
