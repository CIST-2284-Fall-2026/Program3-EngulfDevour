using System.ComponentModel.DataAnnotations;

namespace EngulfDevour.Contracts;

public sealed record BlogSummary(int Id, string Title, DateTime PublishedOn);
public sealed record BlogDetail(int Id, string Title, string Body, DateTime PublishedOn);

public sealed class ContactRequest
{
    [Required, StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [Required, EmailAddress, StringLength(254)]
    public string Email { get; set; } = string.Empty;

    [Required, StringLength(160)]
    public string Subject { get; set; } = string.Empty;

    [Required, StringLength(4000)]
    public string Message { get; set; } = string.Empty;
}