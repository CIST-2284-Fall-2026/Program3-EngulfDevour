using System.Net;
using System.Net.Http.Json;
using EngulfDevour.Contracts;

namespace EngulfDevour.Client;

public sealed class Program7Client(HttpClient http)
{
    public async Task<List<BlogSummary>> GetPostsAsync() =>
        await http.GetFromJsonAsync<List<BlogSummary>>("api/blog") ?? new List<BlogSummary>();

    public async Task<BlogDetail?> GetPostAsync(int id)
    {
        using var response = await http.GetAsync($"api/blog/{id}");
        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            return null;
        }
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<BlogDetail>();
    }

    public async Task SendContactAsync(ContactRequest request)
    {
        using var response = await http.PostAsJsonAsync("api/contact", request);
        response.EnsureSuccessStatusCode();
    }
}