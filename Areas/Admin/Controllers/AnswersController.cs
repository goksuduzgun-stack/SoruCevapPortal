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
    private readonly Repository _repository;

    public AnswersController(Repository repository)
    {
        _repository = repository;
    }

    public IActionResult Index(int? questionId)
    {
        return View(BuildManagement(questionId, new AnswerFormViewModel { QuestionId = questionId ?? 0 }));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Add([Bind(Prefix = nameof(AnswerManagementViewModel.NewAnswer))] AnswerFormViewModel model)
    {
        if (model.QuestionId > 0 && _repository.GetQuestionById(model.QuestionId) == null)
            ModelState.AddModelError("NewAnswer.QuestionId", "Seçilen soru bulunamadı.");

        if (!ModelState.IsValid)
            return View(nameof(Index), BuildManagement(null, model));

        _repository.AddAnswer(new Answer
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
        _repository.DeleteAnswer(id);
        TempData["StatusMessage"] = "Cevap silindi.";
        return RedirectToAction(nameof(Index), new { questionId });
    }

    private AnswerManagementViewModel BuildManagement(int? questionId, AnswerFormViewModel form)
    {
        var questions = _repository.GetQuestions();
        var answers = _repository.GetAnswers(questionId);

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
