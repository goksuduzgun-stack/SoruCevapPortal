using Microsoft.EntityFrameworkCore;
using SoruCevapPortal.Data;
using SoruCevapPortal.Models;

namespace SoruCevapPortal.Repositories;

public class AnswerRepository
{
    private readonly ApplicationDbContext _context;

    public AnswerRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public List<Answer> GetList(int? questionId = null)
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

    public int Count()
    {
        return _context.Answers.Count();
    }

    public void Add(Answer model)
    {
        model.CreatedAt = DateTime.UtcNow;
        _context.Answers.Add(model);
        _context.SaveChanges();
    }

    public void Delete(int id)
    {
        var answer = _context.Answers.Find(id);
        if (answer != null)
        {
            _context.Answers.Remove(answer);
            _context.SaveChanges();
        }
    }
}
