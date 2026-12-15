using System.Diagnostics;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using SoruCevapPortal.Hubs;
using SoruCevapPortal.Models;
using SoruCevapPortal.Repositories;
using SoruCevapPortal.ViewModels;

namespace SoruCevapPortal.Controllers;

public class HomeController : Controller
{
    private readonly IQuestionRepository _questionRepository;
    private readonly ICategoryRepository _categoryRepository;
    private readonly IAnswerRepository _answerRepository;
    private readonly UserManager<AppUser> _userManager;
    private readonly IHubContext<AdminNotificationHub> _hubContext;

    public HomeController(
        IQuestionRepository questionRepository,
        ICategoryRepository categoryRepository,
        IAnswerRepository answerRepository,
        UserManager<AppUser> userManager,
        IHubContext<AdminNotificationHub> hubContext)
    {
        _questionRepository = questionRepository;
        _categoryRepository = categoryRepository;
        _answerRepository = answerRepository;
        _userManager = userManager;
        _hubContext = hubContext;
    }

    public async Task<IActionResult> Index(string? search, int? categoryId, string sort = "latest")
    {
        var allQuestions = await _questionRepository.GetListAsync();
        var filtered = await _questionRepository.SearchAsync(search, categoryId, sort);
        var categories = await _categoryRepository.GetAllAsync();

        return View(new HomeIndexViewModel
        {
            Search = search,
            CategoryId = categoryId,
            CategoryName = categories.FirstOrDefault(c => c.Id == categoryId)?.Name,
            Sort = sort,
            TotalQuestionCount = allQuestions.Count,
            TotalAnswerCount = await _answerRepository.CountAsync(),
            Categories = categories.Select(c => new CategoryLinkViewModel
            {
                Id = c.Id,
                Name = c.Name,
                QuestionCount = allQuestions.Count(q => q.CategoryId == c.Id)
            }).ToList(),
            Questions = filtered.Select(q =>
            {
                var authorName = q.User?.FullName ?? q.User?.UserName ?? "Anonim";
                return new QuestionSummaryViewModel
                {
                    Id = q.Id,
                    Title = q.Title,
                    Excerpt = q.Content.Length > 180 ? q.Content[..180] + "…" : q.Content,
                    CategoryId = q.CategoryId,
                    CategoryName = q.Category?.Name ?? "—",
                    AuthorName = authorName,
                    AuthorInitials = GetInitials(authorName),
                    AnswerCount = q.Answers.Count,
                    ViewCount = q.ViewCount,
                    HasAcceptedAnswer = q.Answers.Any(a => a.IsAccepted),
                    CreatedAt = q.CreatedAt
                };
            }).ToList()
        });
    }

    public async Task<IActionResult> Detail(int id)
    {
        await _questionRepository.IncrementViewCountAsync(id);
        var question = await _questionRepository.GetByIdAsync(id);
        if (question == null) return NotFound();

        var currentUserId = _userManager.GetUserId(User);
        var canManage = User.IsInRole("Admin") || (!string.IsNullOrEmpty(currentUserId) && question.UserId == currentUserId);
        var authorName = question.User?.FullName ?? question.User?.UserName ?? "Anonim";

        return View(new QuestionDetailViewModel
        {
            Id = question.Id,
            Title = question.Title,
            Content = question.Content,
            CategoryId = question.CategoryId,
            CategoryName = question.Category?.Name ?? "—",
            AuthorName = authorName,
            AuthorInitials = GetInitials(authorName),
            AuthorId = question.UserId,
            ViewCount = question.ViewCount,
            CreatedAt = question.CreatedAt,
            CanManageQuestion = canManage,
            Answers = question.Answers
                .OrderByDescending(a => a.IsAccepted)
                .ThenBy(a => a.CreatedAt)
                .Select(a =>
                {
                    var ansAuthor = a.User?.FullName ?? a.User?.UserName ?? "Anonim";
                    return new AnswerItemViewModel
                    {
                        Id = a.Id,
                        Content = a.Content,
                        AuthorName = ansAuthor,
                        AuthorInitials = GetInitials(ansAuthor),
                        IsAccepted = a.IsAccepted,
                        CreatedAt = a.CreatedAt
                    };
                }).ToList()
        });
    }

    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> PostAnswer(int id, string newAnswerContent)
    {
        var question = await _questionRepository.GetByIdAsync(id);
        if (question == null) return NotFound();

        if (string.IsNullOrWhiteSpace(newAnswerContent))
        {
            TempData["ErrorMessage"] = "Cevap içeriği boş olamaz.";
            return RedirectToAction(nameof(Detail), new { id });
        }

        var user = await _userManager.GetUserAsync(User);
        var answer = new Answer
        {
            QuestionId = id,
            Content = newAnswerContent.Trim(),
            UserId = user?.Id
        };

        await _answerRepository.AddAsync(answer);

        await _hubContext.Clients.All.SendAsync("ReceiveNotification", new
        {
            type = "answer",
            title = "Yeni Cevap",
            message = $"{user?.FullName ?? user?.UserName ?? "Bir kullanıcı"} \"{question.Title}\" sorusuna cevap yazdı.",
            url = $"/Admin/Answers?questionId={id}",
            time = DateTime.Now.ToString("HH:mm")
        });

        TempData["StatusMessage"] = "Cevabınız başarıyla eklendi.";
        return RedirectToAction(nameof(Detail), new { id });
    }

    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleAcceptAnswer(int id, int answerId)
    {
        var question = await _questionRepository.GetByIdAsync(id);
        if (question == null) return NotFound();

        var currentUserId = _userManager.GetUserId(User);
        if (!User.IsInRole("Admin") && question.UserId != currentUserId)
            return Forbid();

        await _answerRepository.ToggleAcceptedAsync(answerId);
        return RedirectToAction(nameof(Detail), new { id });
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }

    private static string GetInitials(string name)
    {
        var parts = name.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        if (parts.Length >= 2)
            return $"{char.ToUpperInvariant(parts[0][0])}{char.ToUpperInvariant(parts[1][0])}";
        return parts.Length == 1 ? char.ToUpperInvariant(parts[0][0]).ToString() : "?";
    }
}
