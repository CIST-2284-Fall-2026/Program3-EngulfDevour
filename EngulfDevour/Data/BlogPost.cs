using System.ComponentModel.DataAnnotations;

namespace EngulfDevour.Data;

public sealed class BlogPost
{
    public int Id { get; set; }

    [Required, MaxLength(160)]
    public string Title { get; set; } = string.Empty;

    [Required]
    public string Body { get; set; } = string.Empty;

    public DateTime PublishedOn { get; set; }
}