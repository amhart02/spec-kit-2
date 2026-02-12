using BucketList.Web.Data;
using BucketList.Web.Models;
using Microsoft.EntityFrameworkCore;

namespace BucketList.Web.Services;

public class BucketListItemService
{
    private readonly AppDbContext _context;
    private readonly BucketListService _bucketListService;

    public BucketListItemService(AppDbContext context, BucketListService bucketListService)
    {
        _context = context;
        _bucketListService = bucketListService;
    }

    public async Task<IReadOnlyList<BucketListItem>> GetItemsAsync(Guid listId, string userId)
    {
        var items = await _context.BucketListItems
            .Where(item => item.ListId == listId && item.List.UserId == userId)
            .ToListAsync();

        return items
            .OrderBy(item => item.IsCompleted)
            .ThenBy(item => item.CreatedAt)
            .ToList();
    }

    public async Task<BucketListItem?> GetItemAsync(Guid listId, Guid itemId, string userId)
    {
        return await _context.BucketListItems
            .Include(item => item.List)
            .FirstOrDefaultAsync(item => item.ListId == listId && item.Id == itemId && item.List.UserId == userId);
    }

    public async Task<BucketListItem?> AddAsync(Guid listId, string userId, string title, string? notes)
    {
        var list = await _bucketListService.GetListAsync(listId, userId);
        if (list is null)
        {
            return null;
        }

        var item = new BucketListItem
        {
            ListId = listId,
            Title = title,
            Notes = notes
        };

        _context.BucketListItems.Add(item);
        await _context.SaveChangesAsync();
        await _bucketListService.UpdateLastEditedAsync(listId, userId);
        return item;
    }

    public async Task<BucketListItem?> AddFromIdeaAsync(Guid listId, string userId, Guid ideaId)
    {
        var list = await _bucketListService.GetListAsync(listId, userId);
        if (list is null)
        {
            return null;
        }

        var idea = await _context.Ideas.FirstOrDefaultAsync(entry => entry.Id == ideaId);
        if (idea is null)
        {
            return null;
        }

        var item = new BucketListItem
        {
            ListId = listId,
            IdeaId = idea.Id,
            Title = idea.Title,
            Notes = idea.Description
        };

        _context.BucketListItems.Add(item);
        await _context.SaveChangesAsync();
        await _bucketListService.UpdateLastEditedAsync(listId, userId);
        return item;
    }

    public async Task<bool> UpdateAsync(Guid listId, Guid itemId, string userId, string title, string? notes)
    {
        var item = await GetItemAsync(listId, itemId, userId);
        if (item is null)
        {
            return false;
        }

        item.Title = title;
        item.Notes = notes;

        await _context.SaveChangesAsync();
        await _bucketListService.UpdateLastEditedAsync(listId, userId);
        return true;
    }

    public async Task<bool> DeleteAsync(Guid listId, Guid itemId, string userId)
    {
        var item = await GetItemAsync(listId, itemId, userId);
        if (item is null)
        {
            return false;
        }

        _context.BucketListItems.Remove(item);
        await _context.SaveChangesAsync();
        await _bucketListService.UpdateLastEditedAsync(listId, userId);
        return true;
    }

    public async Task<bool> ToggleCompleteAsync(Guid listId, Guid itemId, string userId)
    {
        var item = await GetItemAsync(listId, itemId, userId);
        if (item is null)
        {
            return false;
        }

        if (item.IsCompleted)
        {
            item.IsCompleted = false;
            item.CompletedAt = null;
        }
        else
        {
            item.IsCompleted = true;
            item.CompletedAt = DateTimeOffset.UtcNow;
        }

        await _context.SaveChangesAsync();
        await _bucketListService.UpdateLastEditedAsync(listId, userId);
        return true;
    }
}
