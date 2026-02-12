using System.ComponentModel.DataAnnotations;

namespace BucketList.Web.Models;

public class BucketListItem : EntityBase
{
    [Required]
    [StringLength(150)]
    public string Title { get; set; } = string.Empty;

    [StringLength(1000)]
    public string? Notes { get; set; }

    public bool IsCompleted { get; set; }

    public DateTimeOffset? CompletedAt { get; set; }

    public Guid? IdeaId { get; set; }
    public Idea? Idea { get; set; }

    public Guid ListId { get; set; }
    public BucketList List { get; set; } = null!;
}
