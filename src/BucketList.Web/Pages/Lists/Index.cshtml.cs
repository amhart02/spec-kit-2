using System.Security.Claims;
using BucketList.Web.Models;
using BucketListModel = BucketList.Web.Models.BucketList;
using BucketList.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace BucketList.Web.Pages.Lists;

[Authorize]
public class IndexModel : PageModel
{
    private readonly BucketListService _bucketListService;
    private readonly UserManager<ApplicationUser> _userManager;

    public IndexModel(BucketListService bucketListService, UserManager<ApplicationUser> userManager)
    {
        _bucketListService = bucketListService;
        _userManager = userManager;
    }

    public sealed record ListCardViewModel(BucketListModel List, int CompletedCount, int TotalCount, int ProgressPercent);

    public IReadOnlyList<ListCardViewModel> Lists { get; private set; } = Array.Empty<ListCardViewModel>();

    public async Task OnGetAsync()
    {
        var userId = _userManager.GetUserId(User) ?? string.Empty;
        var lists = await _bucketListService.GetListsWithItemsAsync(userId);

        Lists = lists.Select(list =>
        {
            var total = list.Items?.Count ?? 0;
            var completed = list.Items?.Count(i => i.IsCompleted) ?? 0;
            var percent = total == 0 ? 0 : (int)Math.Round((completed * 100.0) / total);
            return new ListCardViewModel(list, completed, total, percent);
        }).ToList();
    }
}