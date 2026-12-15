using Microsoft.EntityFrameworkCore;
using SoruCevapPortal.Data;
using SoruCevapPortal.Models;

namespace SoruCevapPortal.Repositories;

public interface IAnswerRepository
{
    Task<List<Answer>> GetListAsync(int? questionId = null);
    Task<Answer?> GetByIdAsync(int id);
    Task<List<Answer>> GetByUserIdAsync(string userId);
    Task<int> CountAsync();
    Task AddAsync(Answer answer);
    Task<bool> DeleteAsync(int id);
    Task<bool> ToggleAcceptedAsync(int answerId);
}

public class AnswerRepository : IAnswerRepository
{
    private readonly ApplicationDbContext _context;

    public AnswerRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public Task<List<Answer>> GetListAsync(int? questionId = null)
    {
        var query = _context.Answers
            .AsNoTracking()
            .Include(a => a.Question)
            .Include(a => a.User)
            .AsQueryable();

        if (questionId.HasValue && questionId.Value > 0)
        {
            query = query.Where(a => a.QuestionId == questionId.Value);
        }

        return query.OrderByDescending(a => a.CreatedAt).ToListAsync();
    }

    public Task<Answer?> GetByIdAsync(int id) =>
        _context.Answers
            .Include(a => a.Question)
            .Include(a => a.User)
            .FirstOrDefaultAsync(a => a.Id == id);

    public Task<List<Answer>> GetByUserIdAsync(string userId) =>
        _context.Answers
            .AsNoTracking()
            .Include(a => a.Question)
            .Where(a => a.UserId == userId)
            .OrderByDescending(a => a.CreatedAt)
            .ToListAsync();

    public Task<int> CountAsync() => _context.Answers.CountAsync();

    public async Task AddAsync(Answer answer)
    {
        answer.CreatedAt = DateTime.UtcNow;
        _context.Answers.Add(answer);
        await _context.SaveChangesAsync();
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var answer = await _context.Answers.FindAsync(id);
        if (answer == null) return false;

        _context.Answers.Remove(answer);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> ToggleAcceptedAsync(int answerId)
    {
        var answer = await _context.Answers.FindAsync(answerId);
        if (answer == null) return false;

        var newState = !answer.IsAccepted;
        if (newState)
        {
            var others = await _context.Answers
                .Where(a => a.QuestionId == answer.QuestionId && a.Id != answerId && a.IsAccepted)
                .ToListAsync();
            foreach (var other in others)
            {
                other.IsAccepted = false;
            }
        }

        answer.IsAccepted = newState;
        await _context.SaveChangesAsync();
        return true;
    }
}
