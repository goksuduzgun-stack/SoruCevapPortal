using Microsoft.EntityFrameworkCore;
using SoruCevapPortal.Data;
using SoruCevapPortal.Models;

namespace SoruCevapPortal.Repositories;

public interface IQuestionRepository
{
    Task<List<Question>> GetListAsync();
    Task<Question?> GetByIdAsync(int id);
    Task<List<Question>> GetByUserIdAsync(string userId);
    Task<List<Question>> SearchAsync(string? term, int? categoryId, string? sort = null);
    Task AddAsync(Question question);
    Task<bool> UpdateAsync(Question model);
    Task<bool> DeleteAsync(int id);
    Task IncrementViewCountAsync(int id);
}

public class QuestionRepository : IQuestionRepository
{
    private readonly ApplicationDbContext _context;

    public QuestionRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public Task<List<Question>> GetListAsync() =>
        _context.Questions
            .AsNoTracking()
            .Include(q => q.Category)
            .Include(q => q.User)
            .Include(q => q.Answers)
            .OrderByDescending(q => q.CreatedAt)
            .ToListAsync();

    public Task<Question?> GetByIdAsync(int id) =>
        _context.Questions
            .Include(q => q.Category)
            .Include(q => q.User)
            .Include(q => q.Answers)
                .ThenInclude(a => a.User)
            .FirstOrDefaultAsync(q => q.Id == id);

    public Task<List<Question>> GetByUserIdAsync(string userId) =>
        _context.Questions
            .AsNoTracking()
            .Include(q => q.Category)
            .Include(q => q.Answers)
            .Where(q => q.UserId == userId)
            .OrderByDescending(q => q.CreatedAt)
            .ToListAsync();

    public Task<List<Question>> SearchAsync(string? term, int? categoryId, string? sort = null)
    {
        var query = _context.Questions
            .AsNoTracking()
            .Include(q => q.Category)
            .Include(q => q.User)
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

        query = sort switch
        {
            "unanswered" => query.Where(q => q.Answers.Count == 0).OrderByDescending(q => q.CreatedAt),
            "popular" => query.OrderByDescending(q => q.Answers.Count).ThenByDescending(q => q.ViewCount),
            _ => query.OrderByDescending(q => q.CreatedAt)
        };

        return query.ToListAsync();
    }

    public async Task AddAsync(Question question)
    {
        question.CreatedAt = DateTime.UtcNow;
        _context.Questions.Add(question);
        await _context.SaveChangesAsync();
    }

    public async Task<bool> UpdateAsync(Question model)
    {
        var question = await _context.Questions.FindAsync(model.Id);
        if (question == null) return false;

        question.Title = model.Title;
        question.Content = model.Content;
        question.CategoryId = model.CategoryId;
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var question = await _context.Questions.FindAsync(id);
        if (question == null) return false;

        _context.Questions.Remove(question);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task IncrementViewCountAsync(int id)
    {
        var question = await _context.Questions.FindAsync(id);
        if (question != null)
        {
            question.ViewCount++;
            await _context.SaveChangesAsync();
        }
    }
}
