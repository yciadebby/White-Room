using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using WhiteRoom.Client.Models;

namespace WhiteRoom.Client.Services;

public sealed record ApiCallResult(bool Succeeded, string Message);

public sealed class AccountApiService(HttpClient http)
{
    public Task<AccountResponse?> GetCurrentAccountAsync(CancellationToken cancellationToken = default)
        => http.GetFromJsonAsync<AccountResponse>("api/account/me", cancellationToken);

    public Task<ApiCallResult> RegisterAsync(RegisterPayload request, CancellationToken cancellationToken = default)
        => PostAsync("api/account/register", request, cancellationToken);

    public Task<ApiCallResult> LoginAsync(LoginPayload request, CancellationToken cancellationToken = default)
        => PostAsync("api/account/login", request, cancellationToken);

    public async Task<ApiCallResult> LogoutAsync(CancellationToken cancellationToken = default)
    {
        using var response = await http.PostAsync("api/account/logout", content: null, cancellationToken);
        return await CreateResultAsync(response, cancellationToken);
    }

    public Task<ApiCallResult> ChangePasswordAsync(PasswordChangePayload request, CancellationToken cancellationToken = default)
        => PostAsync("api/account/change-password", request, cancellationToken);

    public Task<ApiCallResult> RequestPasswordResetAsync(PasswordResetRequestPayload request, CancellationToken cancellationToken = default)
        => PostAsync("api/account/forgot-password", request, cancellationToken);

    public Task<ApiCallResult> ResetPasswordAsync(PasswordResetPayload request, CancellationToken cancellationToken = default)
        => PostAsync("api/account/reset-password", request, cancellationToken);

    public Task<ApiCallResult> UpdateProfileAsync(ProfilePayload request, CancellationToken cancellationToken = default)
        => PostAsync("api/account/profile", request, cancellationToken);

    private async Task<ApiCallResult> PostAsync<TRequest>(string endpoint, TRequest request, CancellationToken cancellationToken)
    {
        using var response = await http.PostAsJsonAsync(endpoint, request, cancellationToken);
        return await CreateResultAsync(response, cancellationToken);
    }

    private static async Task<ApiCallResult> CreateResultAsync(HttpResponseMessage response, CancellationToken cancellationToken)
    {
        var message = await ReadMessageAsync(response, cancellationToken);
        return new ApiCallResult(response.IsSuccessStatusCode, message);
    }

    private static async Task<string> ReadMessageAsync(HttpResponseMessage response, CancellationToken cancellationToken)
    {
        try
        {
            using var json = await response.Content.ReadFromJsonAsync<JsonDocument>(cancellationToken: cancellationToken);
            if (json is not null && json.RootElement.TryGetProperty("message", out var message))
                return message.GetString() ?? "Request could not be completed.";

            if (response.IsSuccessStatusCode) return "";
            return response.StatusCode == HttpStatusCode.Unauthorized
                ? "Email or password was not accepted."
                : "Request could not be completed.";
        }
        catch (JsonException)
        {
            return response.IsSuccessStatusCode ? "" : response.StatusCode == HttpStatusCode.Unauthorized
                ? "Email or password was not accepted."
                : "Request could not be completed.";
        }
    }
}
