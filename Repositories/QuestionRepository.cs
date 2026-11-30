using Microsoft.EntityFrameworkCore;
using SoruCevapPortal.Data;
using SoruCevapPortal.Models;

namespace SoruCevapPortal.Repositories;

public class QuestionRepository
{
    private readonly ApplicationDbContext _context;

    public QuestionRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public List<Question> GetList()
    {
        return _context.Questions
            .AsNoTracking()
            .Include(q => q.Category)
            .Include(q => q.Answers)
            .OrderByDescending(q => q.CreatedAt)
            .ToList();
    }

    public Question? GetById(int id)
    {
        return _context.Questions
            .Include(q => q.Category)
            .Include(q => q.Answers)
            .FirstOrDefault(q => q.Id == id);
    }

    public void Add(Question model)
    {
        model.CreatedAt = DateTime.UtcNow;
        _context.Questions.Add(model);
        _context.SaveChanges();
    }

    public void Update(Question model)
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

    public void Delete(int id)
    {
        var question = _context.Questions.Find(id);
        if (question != null)
        {
            _context.Questions.Remove(question);
            _context.SaveChanges();
        }
    }

    public List<Question> Search(string? term, int? categoryId)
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
}
