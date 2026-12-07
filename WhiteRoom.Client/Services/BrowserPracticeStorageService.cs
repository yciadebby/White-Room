using System.Text.Json;
using Microsoft.JSInterop;
using WhiteRoom.Client.Models;

namespace WhiteRoom.Client.Services;

public sealed class BrowserPracticeStorageService(IJSRuntime js)
{
    private const string StorageKey = "white-room-v1";
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    public async Task<PracticeState> LoadAsync(CancellationToken cancellationToken = default)
    {
        var json = await js.InvokeAsync<string?>("whiteRoomStorage.load", cancellationToken, StorageKey);
        return string.IsNullOrWhiteSpace(json)
            ? new PracticeState()
            : JsonSerializer.Deserialize<PracticeState>(json, JsonOptions) ?? new PracticeState();
    }

    public ValueTask SaveAsync(PracticeState state, CancellationToken cancellationToken = default)
        => js.InvokeVoidAsync("whiteRoomStorage.save", cancellationToken, StorageKey, JsonSerializer.Serialize(state, JsonOptions));

    public ValueTask ClearAsync(CancellationToken cancellationToken = default)
        => js.InvokeVoidAsync("whiteRoomStorage.clear", cancellationToken, StorageKey);
}
