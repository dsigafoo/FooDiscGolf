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
        var client =
            _httpClientFactory.CreateClient("FooDiscGolfApi");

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

    private class AccountMeResponse
    {
        public string UserId { get; set; } = string.Empty;

        public string? Email { get; set; }
    }
}

