using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using SoruCevapPortal.Models;
using SoruCevapPortal.Repositories;
using SoruCevapPortal.ViewModels;

namespace SoruCevapPortal.Controllers;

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
        var allQuestions = _questionRepository.GetList();
        var filtered = _questionRepository.Search(search, categoryId);
        var categories = await _categoryRepository.GetAllAsync();

        return View(new HomeIndexViewModel
        {
            Search = search,
            CategoryId = categoryId,
            CategoryName = categories.FirstOrDefault(c => c.Id == categoryId)?.Name,
            TotalQuestionCount = allQuestions.Count,
            Categories = categories
                .OrderBy(c => c.Name)
                .Select(c => new CategoryLinkViewModel
                {
                    Id = c.Id,
                    Name = c.Name,
                    QuestionCount = allQuestions.Count(q => q.CategoryId == c.Id)
                }).ToList(),
            Questions = filtered.Select(q => new QuestionSummaryViewModel
            {
                Id = q.Id,
                Title = q.Title,
                Excerpt = q.Content.Length > 180 ? q.Content[..180] + "…" : q.Content,
                CategoryName = q.Category?.Name ?? "—",
                AnswerCount = q.Answers.Count,
                CreatedAt = q.CreatedAt
            }).ToList()
        });
    }

    public IActionResult Detail(int id)
    {
        var question = _questionRepository.GetById(id);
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
                .OrderBy(a => a.CreatedAt)
                .Select(a => new AnswerItemViewModel { Content = a.Content, CreatedAt = a.CreatedAt })
                .ToList()
        });
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
