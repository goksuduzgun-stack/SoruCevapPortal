using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.SignalR;
using SoruCevapPortal.Hubs;
using SoruCevapPortal.Models;
using SoruCevapPortal.Repositories;

namespace SoruCevapPortal.Controllers;

[Authorize]
public class QuestionsController : Controller
{
    private readonly IQuestionRepository _questionRepository;
    private readonly ICategoryRepository _categoryRepository;
    private readonly UserManager<AppUser> _userManager;
    private readonly IHubContext<AdminNotificationHub> _hubContext;

    public QuestionsController(
        IQuestionRepository questionRepository,
        ICategoryRepository categoryRepository,
        UserManager<AppUser> userManager,
        IHubContext<AdminNotificationHub> hubContext)
    {
        _questionRepository = questionRepository;
        _categoryRepository = categoryRepository;
        _userManager = userManager;
        _hubContext = hubContext;
    }

    public async Task<IActionResult> MyQuestions()
    {
        var userId = _userManager.GetUserId(User);
        if (string.IsNullOrEmpty(userId)) return Challenge();

        var questions = await _questionRepository.GetByUserIdAsync(userId);
        return View(questions);
    }

    public async Task<IActionResult> Ask()
    {
        await PopulateCategoriesAsync();
        return View(new Question());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Ask(Question model)
    {
        if (!ModelState.IsValid)
        {
            await PopulateCategoriesAsync(model.CategoryId);
            return View(model);
        }

        var user = await _userManager.GetUserAsync(User);
        model.Title = model.Title.Trim();
        model.Content = model.Content.Trim();
        model.UserId = user?.Id;

        await _questionRepository.AddAsync(model);

        await _hubContext.Clients.All.SendAsync("ReceiveNotification", new
        {
            type = "question",
            title = "Yeni Soru",
            message = $"{user?.FullName ?? user?.UserName ?? "Bir kullanıcı"} yeni soru sordu: \"{model.Title}\"",
            url = $"/Admin/Questions/Update/{model.Id}",
            time = DateTime.Now.ToString("HH:mm")
        });

        TempData["StatusMessage"] = "Sorunuz başarıyla yayınlandı.";
        return RedirectToAction("Detail", "Home", new { id = model.Id });
    }

    public async Task<IActionResult> Edit(int id)
    {
        var question = await _questionRepository.GetByIdAsync(id);
        if (question == null) return NotFound();

        var userId = _userManager.GetUserId(User);
        if (!User.IsInRole("Admin") && question.UserId != userId)
            return Forbid();

        await PopulateCategoriesAsync(question.CategoryId);
        return View(question);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(Question model)
    {
        var existing = await _questionRepository.GetByIdAsync(model.Id);
        if (existing == null) return NotFound();

        var userId = _userManager.GetUserId(User);
        if (!User.IsInRole("Admin") && existing.UserId != userId)
            return Forbid();

        if (!ModelState.IsValid)
        {
            await PopulateCategoriesAsync(model.CategoryId);
            return View(model);
        }

        model.Title = model.Title.Trim();
        model.Content = model.Content.Trim();
        await _questionRepository.UpdateAsync(model);

        TempData["StatusMessage"] = "Sorunuz güncellendi.";
        return RedirectToAction("Detail", "Home", new { id = model.Id });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var existing = await _questionRepository.GetByIdAsync(id);
        if (existing == null) return NotFound();

        var userId = _userManager.GetUserId(User);
        if (!User.IsInRole("Admin") && existing.UserId != userId)
            return Forbid();

        await _questionRepository.DeleteAsync(id);
        TempData["StatusMessage"] = "Sorunuz silindi.";
        return RedirectToAction(nameof(MyQuestions));
    }

    private async Task PopulateCategoriesAsync(int? selectedId = null)
    {
        var categories = await _categoryRepository.GetAllAsync();
        ViewBag.Categories = new SelectList(categories, "Id", "Name", selectedId);
    }
}
