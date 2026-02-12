using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using BucketList.Web.Models;
using BucketListModel = BucketList.Web.Models.BucketList;
using BucketList.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace BucketList.Web.Pages.Lists;

[Authorize]
public class DetailsModel : PageModel
{
    private readonly BucketListService _bucketListService;
    private readonly BucketListItemService _bucketListItemService;

    public DetailsModel(BucketListService bucketListService, BucketListItemService bucketListItemService)
    {
        _bucketListService = bucketListService;
        _bucketListItemService = bucketListItemService;
    }

    public Guid ListId { get; private set; }
    public string ListTitle { get; private set; } = string.Empty;
    public string? ListDescription { get; private set; }

    public IReadOnlyList<BucketListItem> Items { get; private set; } = Array.Empty<BucketListItem>();

    [BindProperty]
    public NewItemInput NewItem { get; set; } = new();

    [BindProperty]
    [ValidateNever]
    public EditItemInput? EditItem { get; set; }

    public async Task<IActionResult> OnGetAsync(Guid id, Guid? editItemId = null)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
        var list = await _bucketListService.GetListAsync(id, userId);
        if (list is null)
        {
            return NotFound();
        }

        await PopulateAsync(list, userId, editItemId);
        return Page();
    }

    public async Task<IActionResult> OnPostAddAsync(Guid id)
    {
        ModelState.Remove("EditItem");
        ModelState.Remove("EditItem.Title");
        ModelState.Remove("EditItem.Notes");

        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
        var list = await _bucketListService.GetListAsync(id, userId);
        if (list is null)
        {
            return NotFound();
        }

        var created = await _bucketListItemService.AddAsync(id, userId, NewItem.Title, NewItem.Notes);
        if (created is null)
        {
            ModelState.AddModelError(string.Empty, "Unable to add item. Please try again.");
            await PopulateAsync(list, userId, null);
            return Page();
        }

        return RedirectToPage(new { id });
    }

    public async Task<IActionResult> OnPostToggleAsync(Guid id, Guid itemId)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
        var updated = await _bucketListItemService.ToggleCompleteAsync(id, itemId, userId);
        if (!updated)
        {
            return NotFound();
        }

        return RedirectToPage(new { id });
    }

    public async Task<IActionResult> OnPostDeleteAsync(Guid id, Guid itemId)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
        var deleted = await _bucketListItemService.DeleteAsync(id, itemId, userId);
        if (!deleted)
        {
            return NotFound();
        }

        return RedirectToPage(new { id });
    }

    public async Task<IActionResult> OnPostEditAsync(Guid id)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
        if (EditItem is null)
        {
            return RedirectToPage(new { id });
        }

        var list = await _bucketListService.GetListAsync(id, userId);
        if (list is null)
        {
            return NotFound();
        }

        if (!ModelState.IsValid)
        {
            await PopulateAsync(list, userId, EditItem.Id);
            return Page();
        }

        var updated = await _bucketListItemService.UpdateAsync(id, EditItem.Id, userId, EditItem.Title, EditItem.Notes);
        if (!updated)
        {
            return NotFound();
        }

        return RedirectToPage(new { id });
    }

    private async Task PopulateAsync(BucketListModel list, string userId, Guid? editItemId)
    {
        ListId = list.Id;
        ListTitle = list.Title;
        ListDescription = list.Description;
        Items = await _bucketListItemService.GetItemsAsync(list.Id, userId);

        TotalCount = Items.Count;
        CompletedCount = Items.Count(i => i.IsCompleted);
        ProgressPercent = TotalCount == 0 ? 0 : (int)Math.Round((CompletedCount * 100.0) / TotalCount);

        if (editItemId.HasValue)
        {
            var item = Items.FirstOrDefault(entry => entry.Id == editItemId.Value);
            if (item is not null)
            {
                EditItem = new EditItemInput
                {
                    Id = item.Id,
                    Title = item.Title,
                    Notes = item.Notes
                };
            }
        }
    }

    public class NewItemInput
    {
        public string Title { get; set; } = string.Empty;

        public string? Notes { get; set; }

    }

    public class EditItemInput
    {
        public Guid Id { get; set; }

        [Required]
        [StringLength(150)]
        public string Title { get; set; } = string.Empty;

        [StringLength(1000)]
        public string? Notes { get; set; }

    }

    public int CompletedCount { get; private set; }
    public int TotalCount { get; private set; }
    public int ProgressPercent { get; private set; }
}
