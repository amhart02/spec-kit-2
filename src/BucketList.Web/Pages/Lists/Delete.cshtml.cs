using System.Security.Claims;
using BucketList.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace BucketList.Web.Pages.Lists;

[Authorize]
public class DeleteModel : PageModel
{
    private readonly BucketListService _bucketListService;

    public DeleteModel(BucketListService bucketListService)
    {
        _bucketListService = bucketListService;
    }

    public string Title { get; private set; } = string.Empty;
    public string? Description { get; private set; }

    public async Task<IActionResult> OnGetAsync(Guid id)
    {
        var userId = User.FindFirstValue(System.Security.Claims.ClaimTypes.NameIdentifier) ?? string.Empty;
        var list = await _bucketListService.GetListAsync(id, userId);
        if (list is null)
        {
            return NotFound();
        }

        Title = list.Title;
        Description = list.Description;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(Guid id)
    {
        var userId = User.FindFirstValue(System.Security.Claims.ClaimTypes.NameIdentifier) ?? string.Empty;
        var deleted = await _bucketListService.DeleteAsync(id, userId);
        if (!deleted)
        {
            return NotFound();
        }

        return RedirectToPage("Index");
    }
}
