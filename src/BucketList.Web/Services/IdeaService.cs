using BucketList.Web.Data;
using BucketList.Web.Models;
using Microsoft.EntityFrameworkCore;

namespace BucketList.Web.Services;

public class IdeaService
{
    private readonly AppDbContext _context;

    public IdeaService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<Idea>> GetIdeasAsync(string? query, string? category)
    {
        var ideas = await _context.Ideas.ToListAsync();

        if (!string.IsNullOrWhiteSpace(query))
        {
            var normalizedQuery = query.Trim();
            ideas = ideas
                .Where(idea =>
                    idea.Title.Contains(normalizedQuery, StringComparison.OrdinalIgnoreCase)
                    || (!string.IsNullOrWhiteSpace(idea.Description)
                        && idea.Description.Contains(normalizedQuery, StringComparison.OrdinalIgnoreCase)))
                .ToList();
        }

        if (!string.IsNullOrWhiteSpace(category))
        {
            var normalizedCategory = category.Trim();
            ideas = ideas
                .Where(idea => idea.Category.Trim().Equals(normalizedCategory, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        return ideas
            .OrderBy(idea => idea.Category)
            .ThenBy(idea => idea.Title)
            .ToList();
    }

    public async Task<Idea?> GetIdeaAsync(Guid ideaId)
    {
        return await _context.Ideas.FirstOrDefaultAsync(idea => idea.Id == ideaId);
    }

    public async Task<IReadOnlyList<string>> GetCategoriesAsync()
    {
        var categories = await _context.Ideas
            .Select(idea => idea.Category)
            .ToListAsync();

        return categories
            .Select(category => category.Trim())
            .Where(category => !string.IsNullOrWhiteSpace(category))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .OrderBy(category => category)
            .ToList();
    }
}
