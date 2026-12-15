using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using SoruCevapPortal.Models;
using SoruCevapPortal.Repositories;
using SoruCevapPortal.ViewModels;

namespace SoruCevapPortal.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = "Admin")]
public class AnswersController : Controller
{
    private readonly IAnswerRepository _answerRepository;
    private readonly IQuestionRepository _questionRepository;
    private readonly UserManager<AppUser> _userManager;

    public AnswersController(
        IAnswerRepository answerRepository,
        IQuestionRepository questionRepository,
        UserManager<AppUser> userManager)
    {
        _answerRepository = answerRepository;
        _questionRepository = questionRepository;
        _userManager = userManager;
    }

    public async Task<IActionResult> Index(int? questionId)
    {
        return View(await BuildManagementAsync(questionId, new AnswerFormViewModel { QuestionId = questionId ?? 0 }));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Add([Bind(Prefix = nameof(AnswerManagementViewModel.NewAnswer))] AnswerFormViewModel model)
    {
        if (model.QuestionId > 0 && await _questionRepository.GetByIdAsync(model.QuestionId) == null)
            ModelState.AddModelError("NewAnswer.QuestionId", "Seçilen soru bulunamadı.");

        if (!ModelState.IsValid)
            return View(nameof(Index), await BuildManagementAsync(null, model));

        await _answerRepository.AddAsync(new Answer
        {
            QuestionId = model.QuestionId,
            Content = model.Content.Trim(),
            UserId = _userManager.GetUserId(User)
        });

        TempData["StatusMessage"] = "Cevap eklendi.";
        return RedirectToAction(nameof(Index), new { questionId = model.QuestionId });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id, int? questionId)
    {
        await _answerRepository.DeleteAsync(id);
        TempData["StatusMessage"] = "Cevap silindi.";
        return RedirectToAction(nameof(Index), new { questionId });
    }

    private async Task<AnswerManagementViewModel> BuildManagementAsync(int? questionId, AnswerFormViewModel form)
    {
        var questions = await _questionRepository.GetListAsync();
        var answers = await _answerRepository.GetListAsync(questionId);

        form.Questions = questions
            .OrderBy(q => q.Title)
            .Select(q => new SelectListItem(q.Title, q.Id.ToString()))
            .ToList();

        return new AnswerManagementViewModel
        {
            QuestionId = questionId,
            NewAnswer = form,
            Answers = answers.Select(a => new AnswerListItemViewModel
            {
                Id = a.Id,
                Content = a.Content,
                QuestionId = a.QuestionId,
                QuestionTitle = a.Question?.Title ?? "—",
                CreatedAt = a.CreatedAt
            }).ToList()
        };
    }
}
