using System.Net.Http.Json;

namespace FooDiscGolf.Web.Services;

public class AuthService
{
    private readonly IHttpClientFactory _httpClientFactory;

    public AuthService(IHttpClientFactory httpClientFactory)
    {
        _httpClientFactory = httpClientFactory;
    }

    public async Task<LoginResult> LoginAsync(
        string email,
        string password)
    {
        // Sign-in happens before there is a stored token, so use the
        // client that does not attach the signed-in user's token.
        var httpClient = _httpClientFactory.CreateClient("FooDiscGolfAuthApi");

        var request = new
        {
            email,
            password
        };

        var response = await httpClient.PostAsJsonAsync(
            "/login",
            request);

        if (response.IsSuccessStatusCode)
        {
            var loginResponse =
                await response.Content.ReadFromJsonAsync<LoginResponse>();

            return new LoginResult
            {
                Success = true,
                Response = loginResponse
            };
        }

        if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
        {
            var error = await response.Content
                .ReadFromJsonAsync<IdentityErrorResponse>();

            if (error?.Detail == "NotAllowed")
            {
                return new LoginResult
                {
                    Success = false,
                    Error = "Please confirm your email address before signing in."
                };
            }

            return new LoginResult
            {
                Success = false,
                Error = "Invalid email or password."
            };
        }

        return new LoginResult
        {
            Success = false,
            Error = "Unable to sign in."
        };
    }
}

public class LoginResult
{
    public bool Success { get; set; }
    public string? Error { get; set; }
    public LoginResponse? Response { get; set; }
}

public class LoginResponse
{
    public string TokenType { get; set; } = string.Empty;
    public string AccessToken { get; set; } = string.Empty;
    public int ExpiresIn { get; set; }
    public string RefreshToken { get; set; } = string.Empty;
}

public class IdentityErrorResponse
{
    public string? Type { get; set; }
    public string? Title { get; set; }
    public int? Status { get; set; }
    public string? Detail { get; set; }
    public string? Instance { get; set; }
}