using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SoruCevapPortal.Repositories;
using SoruCevapPortal.ViewModels;

namespace SoruCevapPortal.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize]
public class DashboardController : Controller
{
    private readonly Repository _repository;

    public DashboardController(Repository repository)
    {
        _repository = repository;
    }

    public IActionResult Index()
    {
        var questions = _repository.GetQuestions();
        var categories = _repository.GetCategories();

        return View(new AdminDashboardViewModel
        {
            QuestionCount = questions.Count,
            AnswerCount = _repository.GetAnswerCount(),
            CategoryCount = categories.Count,
            UnansweredCount = questions.Count(q => q.Answers.Count == 0),
            RecentQuestions = questions
                .Take(5)
                .Select(q => new AdminRecentQuestionViewModel
                {
                    Id = q.Id,
                    Title = q.Title,
                    CategoryName = q.Category?.Name ?? "—",
                    AnswerCount = q.Answers.Count,
                    CreatedAt = q.CreatedAt
                }).ToList()
        });
    }
}
