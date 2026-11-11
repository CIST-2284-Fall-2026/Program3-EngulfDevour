using Microsoft.JSInterop;

namespace EngulfDevour.Services;

internal static class BrowserDownload
{
    public static async Task SaveAsync(IJSRuntime js, string fileName, string mediaType, byte[] bytes)
    {
        await using var module = await js.InvokeAsync<IJSObjectReference>("import", "./toolkit-download.js");
        using var stream = new DotNetStreamReference(new MemoryStream(bytes));
        await module.InvokeVoidAsync("saveFile", fileName, mediaType, stream);
    }
}
