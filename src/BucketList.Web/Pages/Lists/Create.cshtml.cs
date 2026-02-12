using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using BucketList.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace BucketList.Web.Pages.Lists;

[Authorize]
public class CreateModel : PageModel
{
    private readonly BucketListService _bucketListService;

    public CreateModel(BucketListService bucketListService)
    {
        _bucketListService = bucketListService;
    }

    [BindProperty]
    public InputModel Input { get; set; } = new();

    public void OnGet()
    {
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
        await _bucketListService.CreateAsync(userId, Input.Title, Input.Description);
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
