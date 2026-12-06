using System.ComponentModel.DataAnnotations;
using EngulfDevour.Contracts;
using EngulfDevour.Data;
using EngulfDevour.Services;
using Microsoft.EntityFrameworkCore;

namespace EngulfDevour;

public static class Program7Api
{
    public static void MapProgram7Api(this WebApplication app)
    {
        var api = app.MapGroup("/api").AllowAnonymous();
        api.MapGet("/blog", ListPostsAsync);
        api.MapGet("/blog/{id:int}", GetPostAsync);
        api.MapPost("/contact", SubmitContactAsync);
    }

    private static async Task<IResult> ListPostsAsync(
        IDbContextFactory<AppDbContext> factory, CancellationToken token)
    {
        await using var db = await factory.CreateDbContextAsync(token);
        var posts = await db.BlogPosts.AsNoTracking()
            .OrderByDescending(post => post.PublishedOn)
            .ThenByDescending(post => post.Id)
            .Select(post => new BlogSummary(post.Id, post.Title, post.PublishedOn))
            .ToListAsync(token);
        return Results.Ok(posts);
    }

    private static async Task<IResult> GetPostAsync(int id,
        IDbContextFactory<AppDbContext> factory, CancellationToken token)
    {
        await using var db = await factory.CreateDbContextAsync(token);
        var post = await db.BlogPosts.AsNoTracking()
            .Where(post => post.Id == id)
            .Select(post => new BlogDetail(post.Id, post.Title, post.Body, post.PublishedOn))
            .SingleOrDefaultAsync(token);
        return post is null
            ? Results.Problem(statusCode: 404, title: "Post not found")
            : Results.Ok(post);
    }

    private static async Task<IResult> SubmitContactAsync(ContactRequest request, ContactService contacts)
    {
        var errors = new List<ValidationResult>();
        if (!Validator.TryValidateObject(request, new ValidationContext(request), errors, true))
        {
            return Results.ValidationProblem(errors
                .SelectMany(error => error.MemberNames.DefaultIfEmpty(string.Empty)
                    .Select(field => (Field: field, Message: error.ErrorMessage ?? "Invalid value.")))
                .GroupBy(error => error.Field)
                .ToDictionary(group => group.Key, group => group.Select(error => error.Message).ToArray()));
        }

        await contacts.SubmitAsync(new ContactSubmission
        {
            Name = request.Name,
            Email = request.Email,
            Subject = request.Subject,
            Message = request.Message
        });
        return Results.Ok(new { sent = true });
    }
}