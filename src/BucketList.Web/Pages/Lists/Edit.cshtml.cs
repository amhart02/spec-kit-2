using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using BucketList.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace BucketList.Web.Pages.Lists;

[Authorize]
public class EditModel : PageModel
{
    private readonly BucketListService _bucketListService;

    public EditModel(BucketListService bucketListService)
    {
        _bucketListService = bucketListService;
    }

    [BindProperty]
    public InputModel Input { get; set; } = new();

    public Guid ListId { get; set; }

    public async Task<IActionResult> OnGetAsync(Guid id)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
        var list = await _bucketListService.GetListAsync(id, userId);
        if (list is null)
        {
            return NotFound();
        }

        ListId = list.Id;
        Input = new InputModel
        {
            Title = list.Title,
            Description = list.Description
        };

        return Page();
    }

    public async Task<IActionResult> OnPostAsync(Guid id)
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
        var updated = await _bucketListService.UpdateAsync(id, userId, Input.Title, Input.Description);
        if (!updated)
        {
            return NotFound();
        }

        return RedirectToPage("Index");
    }

    public class InputModel
    {
        [Required]
        [StringLength(100)]
        public string Title { get; set; } = string.Empty;

        [StringLength(500)]
        public string? Description { get; set; }
    }
}
