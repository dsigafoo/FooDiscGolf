using FooDiscGolf.Web.Models;
using Microsoft.AspNetCore.Components.Authorization;
using System.Collections.Concurrent;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Runtime.InteropServices;
using System.Security.Claims;
using System.Text.Json;
using static Azure.Core.HttpHeader;

namespace FooDiscGolf.Web.Services;

/// <summary>
/// Attaches the signed-in user's API bearer token (stored in the
/// UserApiTokens table) to outgoing FooDiscGolfApi requests and refreshes it
/// when it is expired or rejected.
/// </summary>
public class FooDiscGolfApiAuthenticationHandler : DelegatingHandler
{
    // Refresh this long before the access token actually expires.
    private static readonly TimeSpan RefreshSkew =
        TimeSpan.FromSeconds(60);

    // One refresh at a time per user, so a page that fires several
    // requests with an expired token refreshes once, not once per request.
    private static readonly ConcurrentDictionary<string, SemaphoreSlim>
        RefreshLocks = new();

    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly CircuitServicesAccessor _circuitServicesAccessor;
    private readonly DatabaseApiTokenRepository _tokenRepository;
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly ILogger<FooDiscGolfApiAuthenticationHandler> _logger;

    public FooDiscGolfApiAuthenticationHandler(
        IHttpContextAccessor httpContextAccessor,
        CircuitServicesAccessor circuitServicesAccessor,
        DatabaseApiTokenRepository tokenRepository,
        IHttpClientFactory httpClientFactory,
        ILogger<FooDiscGolfApiAuthenticationHandler> logger)
    {
        _httpContextAccessor = httpContextAccessor;
        _circuitServicesAccessor = circuitServicesAccessor;
        _tokenRepository = tokenRepository;
        _httpClientFactory = httpClientFactory;
        _logger = logger;
    }

    protected override async Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request,
        CancellationToken cancellationToken)
    {
        // Authentication/token-management requests are responsible for
        // supplying their own authorization. Never attach the currently
        // stored user's token to these requests.
        if (IsAuthenticationRequest(request))
        {
            return await base.SendAsync(
                request,
                cancellationToken);
        }

        var userId = await GetCurrentUserIdAsync();

        if (string.IsNullOrWhiteSpace(userId))
        {
            return await base.SendAsync(
                request,
                cancellationToken);
        }

        var token = await _tokenRepository.GetAsync(userId);

        if (token is null ||
            string.IsNullOrWhiteSpace(token.AccessToken))
        {
            return await base.SendAsync(
                request,
                cancellationToken);
        }

        // Refresh proactively when the access token has expired or
        // will expire within the next 60 seconds.
        if (token.AccessTokenExpiresAt <=
            DateTime.UtcNow.Add(RefreshSkew))
        {
            var refreshedToken = await GetFreshTokenAsync(
                userId,
                token,
                cancellationToken);

            if (refreshedToken is null)
            {
                return new HttpResponseMessage(
                    HttpStatusCode.Unauthorized);
            }

            token = refreshedToken;
        }

        request.Headers.Authorization =
            new AuthenticationHeaderValue(
                "Bearer",
                token.AccessToken);

        var response = await base.SendAsync(
            request,
            cancellationToken);

        if (response.StatusCode != HttpStatusCode.Unauthorized)
        {
            return response;
        }

        // The token was rejected even though our expiration check said
        // it was valid. Refresh once and retry.
        response.Dispose();

        var retryToken = await GetFreshTokenAsync(
            userId,
            token,
            cancellationToken);

        if (retryToken is null)
        {
            return new HttpResponseMessage(
                HttpStatusCode.Unauthorized);
        }

        request.Headers.Authorization =
            new AuthenticationHeaderValue(
                "Bearer",
                retryToken.AccessToken);

        return await base.SendAsync(
            request,
            cancellationToken);
    }


    /// <summary>
    /// Determines whether the request is part of the authentication
    /// lifecycle and therefore must not inherit the currently stored
    /// user's bearer token.
    /// </summary>
    private static bool IsAuthenticationRequest(
        HttpRequestMessage request)
    {
        var path = request.RequestUri?.AbsolutePath;

        if (string.IsNullOrWhiteSpace(path))
        {
            return false;
        }

        return path.EndsWith(
                   "/login",
                   StringComparison.OrdinalIgnoreCase)
            || path.EndsWith(
                   "/register",
                   StringComparison.OrdinalIgnoreCase)
            || path.EndsWith(
                   "/refresh",
                   StringComparison.OrdinalIgnoreCase)
            || path.EndsWith(
                   "/logout",
                   StringComparison.OrdinalIgnoreCase);
    }


    private async Task<string?> GetCurrentUserIdAsync()
    {
        // Inside an interactive Blazor circuit, ask the circuit's own
        // AuthenticationStateProvider. The provider injected into this
        // handler would come from the handler's separate DI scope, and
        // IHttpContextAccessor is not reliable in interactive components.
        var circuitServices =
            _circuitServicesAccessor.Services;

        if (circuitServices is not null)
        {
            var provider =
                circuitServices.GetService<
                    AuthenticationStateProvider>();

            if (provider is not null)
            {
                try
                {
                    var state =
                        await provider.GetAuthenticationStateAsync();

                    return state.User.Identity?.IsAuthenticated == true
                        ? state.User.FindFirstValue(
                            ClaimTypes.NameIdentifier)
                        : null;
                }
                catch (InvalidOperationException)
                {
                    // Provider not initialized yet; fall through to
                    // the HTTP request's user.
                }
            }
        }

        // Static SSR, prerendering and minimal API endpoints.
        var user =
            _httpContextAccessor.HttpContext?.User;

        return user?.Identity?.IsAuthenticated == true
            ? user.FindFirstValue(
                ClaimTypes.NameIdentifier)
            : null;
    }


    private async Task<UserApiToken?> GetFreshTokenAsync(
        string userId,
        UserApiToken staleToken,
        CancellationToken cancellationToken)
    {
        var gate = RefreshLocks.GetOrAdd(
            userId,
            _ => new SemaphoreSlim(1, 1));

        await gate.WaitAsync(cancellationToken);

        try
        {
            // Another request may have refreshed while we were waiting.
            var current =
                await _tokenRepository.GetAsync(userId);

            if (current is not null &&
                !string.IsNullOrWhiteSpace(
                    current.AccessToken) &&
                current.AccessToken != staleToken.AccessToken &&
                current.AccessTokenExpiresAt >
                    DateTime.UtcNow.Add(RefreshSkew))
            {
                return current;
            }

            return await RefreshTokenAsync(
                current ?? staleToken,
                cancellationToken);
        }
        finally
        {
            gate.Release();
        }
    }


    private async Task<UserApiToken?> RefreshTokenAsync(
        UserApiToken token,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(token.RefreshToken))
        {
            _logger.LogWarning(
                "No refresh token is stored for user {UserId}.",
                token.ApplicationUserId);

            return null;
        }

        // IMPORTANT:
        // This client does NOT use
        // FooDiscGolfApiAuthenticationHandler.
        var authClient =
            _httpClientFactory.CreateClient(
                "FooDiscGolfAuthApi");

        RefreshResponse? refreshResponse;

        try
        {
            using var response =
                await authClient.PostAsJsonAsync(
                    "refresh",
                    new
                    {
                        RefreshToken = token.RefreshToken
                    },
                    cancellationToken);

            if (!response.IsSuccessStatusCode)
            {
                _logger.LogWarning(
                    "Token refresh for user {UserId} was rejected " +
                    "with status {StatusCode}.",
                    token.ApplicationUserId,
                    (int)response.StatusCode);

                return null;
            }

            refreshResponse =
                await response.Content
                    .ReadFromJsonAsync<RefreshResponse>(
                        cancellationToken:
                            cancellationToken);
        }
        catch (Exception ex) when (
            ex is HttpRequestException or JsonException ||
            (ex is TaskCanceledException &&
             !cancellationToken.IsCancellationRequested))
        {
            _logger.LogWarning(
                ex,
                "Token refresh for user {UserId} failed.",
                token.ApplicationUserId);

            return null;
        }

        if (refreshResponse is null ||
            string.IsNullOrWhiteSpace(
                refreshResponse.AccessToken) ||
            string.IsNullOrWhiteSpace(
                refreshResponse.RefreshToken))
        {
            _logger.LogWarning(
                "Token refresh for user {UserId} returned an " +
                "incomplete response.",
                token.ApplicationUserId);

            return null;
        }

        var saved = await SaveTokenAsync(
            authClient,
            refreshResponse,
            cancellationToken);

        if (!saved)
        {
            // The refresh itself succeeded, so this request can still
            // use the new token. The next request may refresh again if
            // the new token was not persisted.
            _logger.LogWarning(
                "The refreshed token for user {UserId} could not be " +
                "saved; using it for this request only.",
                token.ApplicationUserId);
        }

        token.AccessToken =
            refreshResponse.AccessToken;

        token.RefreshToken =
            refreshResponse.RefreshToken;

        token.AccessTokenExpiresAt =
            DateTime.UtcNow.AddSeconds(
                refreshResponse.ExpiresIn);

        token.UpdatedAt =
            DateTime.UtcNow;

        return token;
    }


    private static async Task<bool> SaveTokenAsync(
        HttpClient authClient,
        RefreshResponse refreshResponse,
        CancellationToken cancellationToken)
    {
        // /api/account/token requires authorization, so explicitly
        // attach the NEW bearer token.
        using var updateRequest =
            new HttpRequestMessage(
                HttpMethod.Post,
                "api/account/token");

        updateRequest.Headers.Authorization =
            new AuthenticationHeaderValue(
                "Bearer",
                refreshResponse.AccessToken);

        updateRequest.Content =
            JsonContent.Create(new
            {
                AccessToken =
                    refreshResponse.AccessToken,

                RefreshToken =
                    refreshResponse.RefreshToken,

                ExpiresIn =
                    refreshResponse.ExpiresIn
            });

        try
        {
            using var updateResponse =
                await authClient.SendAsync(
                    updateRequest,
                    cancellationToken);

            return updateResponse.IsSuccessStatusCode;
        }
        catch (Exception ex) when (
            ex is HttpRequestException ||
            (ex is TaskCanceledException &&
             !cancellationToken.IsCancellationRequested))
        {
            return false;
        }
    }


    private sealed class RefreshResponse
    {
        public string TokenType { get; set; } =
            string.Empty;

        public string AccessToken { get; set; } =
            string.Empty;

        public int ExpiresIn { get; set; }

        public string RefreshToken { get; set; } =
            string.Empty;
    }
}