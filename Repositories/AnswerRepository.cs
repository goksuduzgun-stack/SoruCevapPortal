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

    public Task<List<Answer>> GetListAsync(int? questionId = null)
    {
        var query = _context.Answers
            .AsNoTracking()
            .Include(answer => answer.Question)
            .AsQueryable();

        if (questionId.HasValue)
            query = query.Where(answer => answer.QuestionId == questionId.Value);

        return query
            .OrderByDescending(answer => answer.CreatedAt)
            .ToListAsync();
    }

    public Task<int> CountAsync() => _context.Answers.CountAsync();

    public async Task AddAsync(Answer answer)
    {
        _context.Answers.Add(answer);
        await _context.SaveChangesAsync();
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var answer = await _context.Answers.FindAsync(id);
        if (answer == null)
            return false;

        _context.Answers.Remove(answer);
        await _context.SaveChangesAsync();
        return true;
    }
}
