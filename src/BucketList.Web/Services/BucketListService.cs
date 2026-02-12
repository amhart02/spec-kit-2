using BucketList.Web.Data;
using BucketList.Web.Models;
using BucketListModel = BucketList.Web.Models.BucketList;
using Microsoft.EntityFrameworkCore;

namespace BucketList.Web.Services;

public class BucketListService
{
    private readonly AppDbContext _context;

    public BucketListService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<BucketListModel>> GetListsAsync(string userId)
    {
        var lists = await _context.BucketLists
            .Where(list => list.UserId == userId)
            .ToListAsync();

        return lists
            .OrderByDescending(list => list.LastEditedAt)
            .ToList();
    }

    public async Task<BucketListModel?> GetListAsync(Guid listId, string userId)
    {
        return await _context.BucketLists
            .FirstOrDefaultAsync(list => list.Id == listId && list.UserId == userId);
    }

    public async Task<BucketListModel> CreateAsync(string userId, string title, string? description)
    {
        var now = DateTimeOffset.UtcNow;
        var list = new BucketListModel
        {
            UserId = userId,
            Title = title,
            Description = description,
            LastEditedAt = now
        };

        _context.BucketLists.Add(list);
        await _context.SaveChangesAsync();

        return list;
    }

    public async Task<bool> UpdateAsync(Guid listId, string userId, string title, string? description)
    {
        var list = await GetListAsync(listId, userId);
        if (list is null)
        {
            return false;
        }

        list.Title = title;
        list.Description = description;
        list.LastEditedAt = DateTimeOffset.UtcNow;

        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(Guid listId, string userId)
    {
        var list = await GetListAsync(listId, userId);
        if (list is null)
        {
            return false;
        }

        _context.BucketLists.Remove(list);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> UpdateLastEditedAsync(Guid listId, string userId)
    {
        var list = await GetListAsync(listId, userId);
        if (list is null)
        {
            return false;
        }

        list.LastEditedAt = DateTimeOffset.UtcNow;
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<IReadOnlyList<BucketListModel>> GetListsWithItemsAsync(string userId) {
        return await _context.BucketLists.AsNoTracking().Include(l => l.Items).Where(l => l.UserId == userId).ToListAsync();
    }
}
