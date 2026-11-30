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

    public IActionResult Index(int? questionId)
    {
        return View(BuildManagement(questionId, new AnswerFormViewModel { QuestionId = questionId ?? 0 }));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Add([Bind(Prefix = nameof(AnswerManagementViewModel.NewAnswer))] AnswerFormViewModel model)
    {
        if (model.QuestionId > 0 && _questionRepository.GetById(model.QuestionId) == null)
            ModelState.AddModelError("NewAnswer.QuestionId", "Seçilen soru bulunamadı.");

        if (!ModelState.IsValid)
            return View(nameof(Index), BuildManagement(null, model));

        _answerRepository.Add(new Answer
        {
            QuestionId = model.QuestionId,
            Content = model.Content.Trim()
        });

        TempData["StatusMessage"] = "Cevap eklendi.";
        return RedirectToAction(nameof(Index), new { questionId = model.QuestionId });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Delete(int id, int? questionId)
    {
        _answerRepository.Delete(id);
        TempData["StatusMessage"] = "Cevap silindi.";
        return RedirectToAction(nameof(Index), new { questionId });
    }

    private AnswerManagementViewModel BuildManagement(int? questionId, AnswerFormViewModel form)
    {
        var questions = _questionRepository.GetList();
        var answers = _answerRepository.GetList(questionId);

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
