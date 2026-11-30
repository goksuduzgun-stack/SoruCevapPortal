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
    private readonly Repository _repository;

    public QuestionsController(Repository repository)
    {
        _repository = repository;
    }

    public IActionResult Index(string? search, int? categoryId)
    {
        var categories = _repository.GetCategories();
        ViewBag.Categories = new SelectList(categories, "Id", "Name", categoryId);
        ViewBag.Search = search;
        ViewBag.CategoryId = categoryId;

        var questions = _repository.SearchQuestions(search, categoryId);
        return View(questions);
    }

    [HttpGet]
    public IActionResult Search(string? term, int? categoryId)
    {
        var questions = _repository.SearchQuestions(term, categoryId);
        return Json(questions.Select(q => new
        {
            q.Id,
            q.Title,
            CategoryName = q.Category?.Name ?? "—",
            AnswerCount = q.Answers.Count,
            q.CreatedAt
        }));
    }

    public IActionResult Add()
    {
        var categories = _repository.GetCategories();
        ViewBag.Categories = new SelectList(categories, "Id", "Name");
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Add(Question model)
    {
        if (!ModelState.IsValid)
        {
            var categories = _repository.GetCategories();
            ViewBag.Categories = new SelectList(categories, "Id", "Name", model.CategoryId);
            return View(model);
        }

        _repository.AddQuestion(model);
        TempData["StatusMessage"] = "Soru başarıyla eklendi.";
        return RedirectToAction("Index");
    }

    public IActionResult Update(int id)
    {
        var question = _repository.GetQuestionById(id);
        if (question == null)
        {
            return NotFound();
        }

        var categories = _repository.GetCategories();
        ViewBag.Categories = new SelectList(categories, "Id", "Name", question.CategoryId);
        return View(question);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Update(Question model)
    {
        if (!ModelState.IsValid)
        {
            var categories = _repository.GetCategories();
            ViewBag.Categories = new SelectList(categories, "Id", "Name", model.CategoryId);
            return View(model);
        }

        _repository.UpdateQuestion(model);
        TempData["StatusMessage"] = "Soru başarıyla güncellendi.";
        return RedirectToAction("Index");
    }

    public IActionResult Delete(int id)
    {
        var question = _repository.GetQuestionById(id);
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
        _repository.DeleteQuestion(model.Id);
        TempData["StatusMessage"] = "Soru silindi.";
        return RedirectToAction("Index");
    }
}
