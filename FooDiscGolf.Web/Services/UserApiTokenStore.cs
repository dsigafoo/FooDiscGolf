using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace FooDiscGolf.Web.Services;

public class UserApiTokenStore
{
    private readonly IHttpClientFactory _httpClientFactory;

    public UserApiTokenStore(
        IHttpClientFactory httpClientFactory)
    {
        _httpClientFactory = httpClientFactory;
    }

    public async Task<string?> GetUserIdAsync(
        string accessToken)
    {
        // Handler-free client: the caller supplies the bearer token.
        var client =
            _httpClientFactory.CreateClient("FooDiscGolfAuthApi");

        client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue(
                "Bearer",
                accessToken);

        var response =
            await client.GetAsync("api/account/me");

        if (!response.IsSuccessStatusCode)
        {
            return null;
        }

        var result =
            await response.Content.ReadFromJsonAsync<AccountMeResponse>();

        return result?.UserId;
    }

    public async Task<bool> SaveTokenAsync(
        string accessToken,
        string refreshToken,
        int expiresIn)
    {
        // Handler-free client: the caller supplies the bearer token.
        var client =
            _httpClientFactory.CreateClient("FooDiscGolfAuthApi");

        client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue(
                "Bearer",
                accessToken);

        var request = new
        {
            AccessToken = accessToken,
            RefreshToken = refreshToken,
            ExpiresIn = expiresIn
        };

        var response =
            await client.PostAsJsonAsync(
                "api/account/token",
                request);

        return response.IsSuccessStatusCode;
    }

    /// <summary>
    /// Deletes the signed-in user's stored token. Uses the normal API
    /// client, so the current user's token is attached automatically.
    /// Best effort: returns false instead of throwing.
    /// </summary>
    public async Task<bool> DeleteTokenAsync()
    {
        try
        {
            var client =
                _httpClientFactory.CreateClient("FooDiscGolfApi");

            using var response =
                await client.DeleteAsync("api/account/token");

            return response.IsSuccessStatusCode;
        }
        catch (HttpRequestException)
        {
            return false;
        }
    }

    private class AccountMeResponse
    {
        public string UserId { get; set; } = string.Empty;

        public string? Email { get; set; }
    }
}
