using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SoruCevapPortal.Models;
using SoruCevapPortal.Repositories;
using SoruCevapPortal.ViewModels;

namespace SoruCevapPortal.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize]
public class DashboardController : Controller
{
    private readonly QuestionRepository _questionRepository;
    private readonly AnswerRepository _answerRepository;
    private readonly IRepository<Category> _categoryRepository;

    public DashboardController(
        QuestionRepository questionRepository,
        AnswerRepository answerRepository,
        IRepository<Category> categoryRepository)
    {
        _questionRepository = questionRepository;
        _answerRepository = answerRepository;
        _categoryRepository = categoryRepository;
    }

    public async Task<IActionResult> Index()
    {
        var questions = await _questionRepository.GetListAsync();
        var categories = await _categoryRepository.GetAllAsync();

        return View(new AdminDashboardViewModel
        {
            QuestionCount = questions.Count,
            AnswerCount = await _answerRepository.CountAsync(),
            CategoryCount = categories.Count,
            UnansweredCount = questions.Count(question => question.Answers.Count == 0),
            RecentQuestions = questions
                .Take(5)
                .Select(question => new AdminRecentQuestionViewModel
                {
                    Id = question.Id,
                    Title = question.Title,
                    CategoryName = question.Category?.Name ?? "—",
                    AnswerCount = question.Answers.Count,
                    CreatedAt = question.CreatedAt
                }).ToList()
        });
    }
}
