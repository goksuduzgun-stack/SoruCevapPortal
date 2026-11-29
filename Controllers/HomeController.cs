using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using SoruCevapPortal.Models;
using SoruCevapPortal.Repositories;
using SoruCevapPortal.ViewModels;

namespace SoruCevapPortal.Controllers;

/// <summary>
/// Herkese açık (giriş gerektirmeyen) sayfalar. Uygulama ilk açıldığında bu controller çalışır.
/// </summary>
public class HomeController : Controller
{
    private readonly QuestionRepository _questionRepository;
    private readonly IRepository<Category> _categoryRepository;

    public HomeController(QuestionRepository questionRepository, IRepository<Category> categoryRepository)
    {
        _questionRepository = questionRepository;
        _categoryRepository = categoryRepository;
    }

    public async Task<IActionResult> Index(string? search, int? categoryId)
    {
        var allQuestions = await _questionRepository.GetListAsync();
        var filtered = await _questionRepository.SearchAsync(search, categoryId);
        var categories = await _categoryRepository.GetAllAsync();

        return View(new HomeIndexViewModel
        {
            Search = search,
            CategoryId = categoryId,
            CategoryName = categories.FirstOrDefault(category => category.Id == categoryId)?.Name,
            TotalQuestionCount = allQuestions.Count,
            Categories = categories
                .OrderBy(category => category.Name)
                .Select(category => new CategoryLinkViewModel
                {
                    Id = category.Id,
                    Name = category.Name,
                    QuestionCount = allQuestions.Count(question => question.CategoryId == category.Id)
                }).ToList(),
            Questions = filtered.Select(question => new QuestionSummaryViewModel
            {
                Id = question.Id,
                Title = question.Title,
                Excerpt = question.Content.Length > 180 ? question.Content[..180] + "…" : question.Content,
                CategoryName = question.Category?.Name ?? "—",
                AnswerCount = question.Answers.Count,
                CreatedAt = question.CreatedAt
            }).ToList()
        });
    }

    public async Task<IActionResult> Detail(int id)
    {
        var question = await _questionRepository.GetByIdAsync(id);
        if (question == null)
            return NotFound();

        return View(new QuestionDetailViewModel
        {
            Id = question.Id,
            Title = question.Title,
            Content = question.Content,
            CategoryId = question.CategoryId,
            CategoryName = question.Category?.Name ?? "—",
            CreatedAt = question.CreatedAt,
            Answers = question.Answers
                .OrderBy(answer => answer.CreatedAt)
                .Select(answer => new AnswerItemViewModel { Content = answer.Content, CreatedAt = answer.CreatedAt })
                .ToList()
        });
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
