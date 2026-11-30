using System.ComponentModel.DataAnnotations;

namespace EngulfDevour.Data;

public sealed class ContactSubmission
{
    public int Id { get; set; }

    [Required, StringLength(100)]
    public string Name { get; set; } = "";

    [Required, EmailAddress, StringLength(254)]
    public string Email { get; set; } = "";

    [Required, StringLength(160)]
    public string Subject { get; set; } = "";

    [Required, StringLength(4000)]
    public string Message { get; set; } = "";

    public DateTime SubmittedAtUtc { get; set; }
}
