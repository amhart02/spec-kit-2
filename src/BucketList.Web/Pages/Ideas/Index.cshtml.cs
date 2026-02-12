using BucketList.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace BucketList.Web.Pages.Ideas;

[Authorize]
public class IndexModel : PageModel
{
    private readonly IdeaService _ideaService;
    private readonly BucketListItemService _bucketListItemService;

    public IndexModel(IdeaService ideaService, BucketListItemService bucketListItemService)
    {
        _ideaService = ideaService;
        _bucketListItemService = bucketListItemService;
    }

    public IReadOnlyList<Models.Idea> Ideas { get; private set; } = Array.Empty<Models.Idea>();
    public IReadOnlyList<string> Categories { get; private set; } = Array.Empty<string>();

    public string? Query { get; private set; }
    public string? Category { get; private set; }
    public Guid? ListId { get; private set; }

    public async Task OnGetAsync(string? q, string? category, Guid? listId)
    {
        Query = q;
        Category = category;
        ListId = listId;

        Categories = await _ideaService.GetCategoriesAsync();
        Ideas = await _ideaService.GetIdeasAsync(q, category);
    }

    public async Task<IActionResult> OnPostAddAsync(Guid ideaId, Guid listId)
    {
        var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ?? string.Empty;
        var added = await _bucketListItemService.AddFromIdeaAsync(listId, userId, ideaId);
        if (added is null)
        {
            return NotFound();
        }

        return RedirectToPage("/Lists/Details", new { id = listId });
    }
}
