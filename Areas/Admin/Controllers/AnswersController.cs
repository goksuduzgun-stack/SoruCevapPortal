using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using SoruCevapPortal.Models;
using SoruCevapPortal.Repositories;
using SoruCevapPortal.ViewModels;

namespace SoruCevapPortal.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize]
public class AnswersController : Controller
{
    private readonly AnswerRepository _answerRepository;
    private readonly QuestionRepository _questionRepository;

    public AnswersController(AnswerRepository answerRepository, QuestionRepository questionRepository)
    {
        _answerRepository = answerRepository;
        _questionRepository = questionRepository;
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
            CreatedAt = DateTime.UtcNow
        });

        TempData["StatusMessage"] = "Cevap eklendi.";
        return RedirectToAction(nameof(Index), new { questionId = model.QuestionId });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id, int? questionId)
    {
        if (!await _answerRepository.DeleteAsync(id))
            return NotFound();

        TempData["StatusMessage"] = "Cevap silindi.";
        return RedirectToAction(nameof(Index), new { questionId });
    }

    private async Task<AnswerManagementViewModel> BuildManagementAsync(int? questionId, AnswerFormViewModel form)
    {
        var questions = await _questionRepository.GetListAsync();
        var answers = await _answerRepository.GetListAsync(questionId);

        form.Questions = questions
            .OrderBy(question => question.Title)
            .Select(question => new SelectListItem(question.Title, question.Id.ToString()))
            .ToList();

        return new AnswerManagementViewModel
        {
            QuestionId = questionId,
            NewAnswer = form,
            Answers = answers.Select(answer => new AnswerListItemViewModel
            {
                Id = answer.Id,
                Content = answer.Content,
                QuestionId = answer.QuestionId,
                QuestionTitle = answer.Question?.Title ?? "—",
                CreatedAt = answer.CreatedAt
            }).ToList()
        };
    }
}
