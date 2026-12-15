using Microsoft.EntityFrameworkCore;
using SoruCevapPortal.Data;
using SoruCevapPortal.Models;

namespace SoruCevapPortal.Repositories;

public interface ICategoryRepository
{
    Task<List<Category>> GetAllAsync();
    Task<Category?> GetByIdAsync(int id);
    Task<bool> ExistsByNameAsync(string name, int? excludeId = null);
    Task<bool> HasQuestionsAsync(int id);
    Task AddAsync(Category category);
    Task<bool> UpdateAsync(Category category);
    Task<bool> DeleteAsync(int id);
}

public class CategoryRepository : ICategoryRepository
{
    private readonly ApplicationDbContext _context;

    public CategoryRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public Task<List<Category>> GetAllAsync() =>
        _context.Categories
            .AsNoTracking()
            .Include(c => c.Questions)
            .OrderBy(c => c.Name)
            .ToListAsync();

    public Task<Category?> GetByIdAsync(int id) =>
        _context.Categories.FindAsync(id).AsTask();

    public Task<bool> ExistsByNameAsync(string name, int? excludeId = null)
    {
        var normalized = name.Trim().ToLower();
        return _context.Categories.AnyAsync(c =>
            c.Name.ToLower() == normalized && (!excludeId.HasValue || c.Id != excludeId.Value));
    }

    public Task<bool> HasQuestionsAsync(int id) =>
        _context.Questions.AnyAsync(q => q.CategoryId == id);

    public async Task AddAsync(Category category)
    {
        _context.Categories.Add(category);
        await _context.SaveChangesAsync();
    }

    public async Task<bool> UpdateAsync(Category model)
    {
        var category = await _context.Categories.FindAsync(model.Id);
        if (category == null) return false;

        category.Name = model.Name.Trim();
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var category = await _context.Categories.FindAsync(id);
        if (category == null) return false;

        _context.Categories.Remove(category);
        await _context.SaveChangesAsync();
        return true;
    }
}
