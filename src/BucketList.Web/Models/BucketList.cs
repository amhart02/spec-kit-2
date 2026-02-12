using System.ComponentModel.DataAnnotations;

namespace BucketList.Web.Models;

public class BucketList : EntityBase
{
    [Required]
    [StringLength(100)]
    public string Title { get; set; } = string.Empty;

    [StringLength(500)]
    public string? Description { get; set; }

    public string UserId { get; set; } = string.Empty;
    public ApplicationUser User { get; set; } = null!;

    public ICollection<BucketListItem> Items { get; set; } = new List<BucketListItem>();

    public DateTimeOffset LastEditedAt { get; set; } = DateTimeOffset.UtcNow;
}
