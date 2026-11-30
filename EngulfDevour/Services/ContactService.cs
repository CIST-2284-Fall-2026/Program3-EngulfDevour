using EngulfDevour.Data;
using Microsoft.EntityFrameworkCore;

namespace EngulfDevour.Services;

public sealed class ContactService(IDbContextFactory<AppDbContext> factory)
{
    public async Task SubmitAsync(ContactSubmission message)
    {
        var entry = new ContactSubmission
        {
            Name = message.Name.Trim(),
            Email = message.Email.Trim(),
            Subject = message.Subject.Trim(),
            Message = message.Message.Trim(),
            SubmittedAtUtc = DateTime.UtcNow
        };

        await using var db = await factory.CreateDbContextAsync();
        db.ContactSubmissions.Add(entry);
        await db.SaveChangesAsync();
    }

    public async Task<List<ContactSubmission>> ReadAsync()
    {
        await using var db = await factory.CreateDbContextAsync();
        return await db.ContactSubmissions.AsNoTracking()
            .OrderByDescending(message => message.Id)
            .ToListAsync();
    }
}
