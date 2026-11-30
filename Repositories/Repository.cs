using Microsoft.EntityFrameworkCore;
using SoruCevapPortal.Data;
using SoruCevapPortal.Models;

namespace SoruCevapPortal.Repositories;

public class Repository
{
    private readonly ApplicationDbContext _context;

    public Repository(ApplicationDbContext context)
    {
        _context = context;
    }

    public List<Question> GetQuestions()
    {
        return _context.Questions
            .AsNoTracking()
            .Include(q => q.Category)
            .Include(q => q.Answers)
            .OrderByDescending(q => q.CreatedAt)
            .ToList();
    }

    public Question? GetQuestionById(int id)
    {
        return _context.Questions
            .Include(q => q.Category)
            .Include(q => q.Answers)
            .FirstOrDefault(q => q.Id == id);
    }

    public void AddQuestion(Question model)
    {
        model.CreatedAt = DateTime.UtcNow;
        _context.Questions.Add(model);
        _context.SaveChanges();
    }

    public void UpdateQuestion(Question model)
    {
        var question = _context.Questions.Find(model.Id);
        if (question != null)
        {
            question.Title = model.Title;
            question.Content = model.Content;
            question.CategoryId = model.CategoryId;
            _context.SaveChanges();
        }
    }

    public void DeleteQuestion(int id)
    {
        var question = _context.Questions.Find(id);
        if (question != null)
        {
            _context.Questions.Remove(question);
            _context.SaveChanges();
        }
    }

    public List<Question> SearchQuestions(string? term, int? categoryId)
    {
        var query = _context.Questions
            .AsNoTracking()
            .Include(q => q.Category)
            .Include(q => q.Answers)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(term))
        {
            var s = term.Trim();
            query = query.Where(q => q.Title.Contains(s) || q.Content.Contains(s));
        }

        if (categoryId.HasValue && categoryId.Value > 0)
        {
            query = query.Where(q => q.CategoryId == categoryId.Value);
        }

        return query.OrderByDescending(q => q.CreatedAt).ToList();
    }

    public List<Answer> GetAnswers(int? questionId = null)
    {
        var query = _context.Answers
            .AsNoTracking()
            .Include(a => a.Question)
            .AsQueryable();

        if (questionId.HasValue && questionId.Value > 0)
        {
            query = query.Where(a => a.QuestionId == questionId.Value);
        }

        return query.OrderByDescending(a => a.CreatedAt).ToList();
    }

    public int GetAnswerCount()
    {
        return _context.Answers.Count();
    }

    public void AddAnswer(Answer model)
    {
        model.CreatedAt = DateTime.UtcNow;
        _context.Answers.Add(model);
        _context.SaveChanges();
    }

    public void DeleteAnswer(int id)
    {
        var answer = _context.Answers.Find(id);
        if (answer != null)
        {
            _context.Answers.Remove(answer);
            _context.SaveChanges();
        }
    }

    public List<Category> GetCategories()
    {
        return _context.Categories
            .AsNoTracking()
            .OrderBy(c => c.Name)
            .ToList();
    }

    public Category? GetCategoryById(int id)
    {
        return _context.Categories.Find(id);
    }

    public void AddCategory(Category model)
    {
        _context.Categories.Add(model);
        _context.SaveChanges();
    }

    public void DeleteCategory(int id)
    {
        var category = _context.Categories.Find(id);
        if (category != null)
        {
            _context.Categories.Remove(category);
            _context.SaveChanges();
        }
    }
}
