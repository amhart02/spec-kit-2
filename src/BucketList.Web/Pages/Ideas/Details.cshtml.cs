using BucketList.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace BucketList.Web.Pages.Ideas;

[Authorize]
public class DetailsModel : PageModel
{
    private readonly IdeaService _ideaService;
    private readonly BucketListItemService _bucketListItemService;

    public DetailsModel(IdeaService ideaService, BucketListItemService bucketListItemService)
    {
        _ideaService = ideaService;
        _bucketListItemService = bucketListItemService;
    }

    public string IdeaTitle { get; private set; } = string.Empty;
    public string Category { get; private set; } = string.Empty;
    public string? Description { get; private set; }
    public Guid? ListId { get; private set; }

    public async Task<IActionResult> OnGetAsync(Guid id, Guid? listId)
    {
        var idea = await _ideaService.GetIdeaAsync(id);
        if (idea is null)
        {
            return NotFound();
        }

        IdeaTitle = idea.Title;
        Category = idea.Category;
        Description = idea.Description;
        ListId = listId;
        return Page();
    }

    public async Task<IActionResult> OnPostAddAsync(Guid id, Guid listId)
    {
        var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ?? string.Empty;
        var added = await _bucketListItemService.AddFromIdeaAsync(listId, userId, id);
        if (added is null)
        {
            return NotFound();
        }

        return RedirectToPage("/Lists/Details", new { id = listId });
    }
}
