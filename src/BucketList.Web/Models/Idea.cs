using System.ComponentModel.DataAnnotations;

namespace BucketList.Web.Models;

public class Idea : EntityBase
{
    [Required]
    [StringLength(150)]
    public string Title { get; set; } = string.Empty;

    [StringLength(1000)]
    public string? Description { get; set; }

    [StringLength(100)]
    public string Category { get; set; } = string.Empty;
}
