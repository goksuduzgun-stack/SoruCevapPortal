using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SoruCevapPortal.Models;
using SoruCevapPortal.Repositories;
using SoruCevapPortal.ViewModels;

namespace SoruCevapPortal.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public class DashboardController : Controller
{
    private readonly IQuestionRepository _questionRepository;
    private readonly IAnswerRepository _answerRepository;
    private readonly ICategoryRepository _categoryRepository;
    private readonly UserManager<AppUser> _userManager;

    public DashboardController(
        IQuestionRepository questionRepository,
        IAnswerRepository answerRepository,
        ICategoryRepository categoryRepository,
        UserManager<AppUser> userManager)
    {
        _questionRepository = questionRepository;
        _answerRepository = answerRepository;
        _categoryRepository = categoryRepository;
        _userManager = userManager;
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
            UserCount = await _userManager.Users.CountAsync(),
            UnansweredCount = questions.Count(q => q.Answers.Count == 0),
            RecentQuestions = questions
                .Take(5)
                .Select(q => new AdminRecentQuestionViewModel
                {
                    Id = q.Id,
                    Title = q.Title,
                    CategoryName = q.Category?.Name ?? "—",
                    AuthorName = q.User?.FullName ?? q.User?.UserName ?? "Anonim",
                    AnswerCount = q.Answers.Count,
                    CreatedAt = q.CreatedAt
                }).ToList()
        });
    }
}
