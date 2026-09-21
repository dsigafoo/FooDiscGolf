using FooDiscGolf.Web.Components;
using FooDiscGolf.Web.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using System.Net;
using System.Net.Http.Headers;
using System.Security.Claims;

var builder = WebApplication.CreateBuilder(args);

//
// Razor / Blazor
//
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddCascadingAuthenticationState();
builder.Services.AddCircuitServicesAccessor();

//
// FooDiscGolf API client
//
// This client is used for normal authenticated API requests.
// FooDiscGolfApiAuthenticationHandler adds/refreshes the user's API token.
//
builder.Services.AddHttpClient("FooDiscGolfApi", client =>
{
    client.BaseAddress = new Uri(
        builder.Configuration["ApiSettings:BaseUrl"]!);
})
.AddHttpMessageHandler<FooDiscGolfApiAuthenticationHandler>();

//
// Authentication/API client
//
// IMPORTANT:
// This client does NOT use FooDiscGolfApiAuthenticationHandler.
//
// It is used for login, refresh, and other authentication operations
// where we explicitly control which bearer token is sent.
//
builder.Services.AddHttpClient("FooDiscGolfAuthApi", client =>
{
    client.BaseAddress = new Uri(
        builder.Configuration["ApiSettings:BaseUrl"]!);
});

builder.Services.AddHttpContextAccessor();

//
// Web authentication
//
builder.Services
    .AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/login";
        options.LogoutPath = "/logout";

        //
        // FooDiscGolf web session timeout.
        //
        // If the browser stops making session keep-alive requests,
        // the authentication cookie will expire after 30 minutes.
        //
        options.ExpireTimeSpan = TimeSpan.FromMinutes(30);

        //
        // Activity renews the cookie lifetime.
        //
        options.SlidingExpiration = true;

        //
        // If the cookie has expired, return 401 instead of trying
        // to redirect an API/AJAX request to the login page.
        //
        options.Events.OnRedirectToLogin = context =>
        {
            if (context.Request.Path.StartsWithSegments("/account"))
            {
                context.Response.StatusCode =
                    (int)HttpStatusCode.Unauthorized;

                return Task.CompletedTask;
            }

            context.Response.Redirect(context.RedirectUri);
            return Task.CompletedTask;
        };
    });

builder.Services.AddAuthorization();

//
// FooDiscGolf services
//
builder.Services.AddScoped<AuthService>();
builder.Services.AddScoped<FooDiscGolfApiService>();
builder.Services.AddScoped<UserApiTokenStore>();
builder.Services.AddScoped<DatabaseApiTokenRepository>();

builder.Services.AddTransient<FooDiscGolfApiAuthenticationHandler>();

//
// Session timeout monitor
//
builder.Services.AddScoped<SessionTimeoutService>();

var app = builder.Build();

//
// HTTP pipeline
//
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseStaticFiles();
app.UseAntiforgery();

app.UseAuthentication();
app.UseAuthorization();

//
// LOGIN
//
app.MapPost("/account/login", async (
    HttpContext httpContext,
    AuthService authService,
    UserApiTokenStore tokenStore,
    IHttpClientFactory httpClientFactory) =>
{
    var form = await httpContext.Request.ReadFormAsync();

    var email = form["Email"].ToString();
    var password = form["Password"].ToString();

    if (string.IsNullOrWhiteSpace(email) ||
        string.IsNullOrWhiteSpace(password))
    {
        return Results.Redirect("/login?error=1");
    }

    var result = await authService.LoginAsync(email, password);

    if (!result.Success ||
        result.Response is null)
    {
        return Results.Redirect(
            $"/login?error={Uri.EscapeDataString(
                result.Error ?? "Unable to sign in.")}");
    }

    var accessToken = result.Response.AccessToken;
    var refreshToken = result.Response.RefreshToken;
    var expiresIn = result.Response.ExpiresIn;

    //
    // Use the newly issued access token to identify the
    // ApplicationUser associated with this login.
    //
    var userId =
        await tokenStore.GetUserIdAsync(accessToken);

    if (string.IsNullOrWhiteSpace(userId))
    {
        return Results.Redirect(
            "/login?error=Unable%20to%20identify%20your%20account.");
    }

    //
    // Create the token record if this is the first login.
    // Update it if the user already has a token record.
    //
    var tokenSaved =
        await tokenStore.SaveTokenAsync(
            accessToken,
            refreshToken,
            expiresIn);

    if (!tokenSaved)
    {
        return Results.Redirect(
            "/login?error=Unable%20to%20save%20your%20login%20session.");
    }

    //
    // Use the access token for the immediate Player lookup.
    //
    // This must be the handler-free client so a different signed-in
    // user's stored token can never replace the token we just received.
    //
    var apiClient =
        httpClientFactory.CreateClient("FooDiscGolfAuthApi");

    apiClient.DefaultRequestHeaders.Authorization =
        new AuthenticationHeaderValue(
            "Bearer",
            accessToken);

    var playerResponse =
        await apiClient.GetAsync("api/Players/me");

    //
    // Create the web authentication cookie.
    //
    var claims = new List<Claim>
    {
        new(ClaimTypes.NameIdentifier, userId),
        new(ClaimTypes.Name, email),
        new(ClaimTypes.Email, email)
    };

    var identity = new ClaimsIdentity(
        claims,
        CookieAuthenticationDefaults.AuthenticationScheme);

    var principal = new ClaimsPrincipal(identity);

    //
    // IMPORTANT:
    //
    // This is intentionally NOT persistent.
    //
    // The server-side authentication cookie is controlled by the
    // 30-minute inactivity timeout configured above.
    //
    var authenticationProperties =
        new AuthenticationProperties
        {
            IsPersistent = false,
            AllowRefresh = true
        };

    await httpContext.SignInAsync(
        CookieAuthenticationDefaults.AuthenticationScheme,
        principal,
        authenticationProperties);

    //
    // Player doesn't exist yet.
    //
    if (playerResponse.StatusCode ==
        HttpStatusCode.NotFound)
    {
        return Results.Redirect("/players/create");
    }

    //
    // Player lookup failed.
    //
    if (!playerResponse.IsSuccessStatusCode)
    {
        return Results.Redirect(
            "/login?error=Unable%20to%20load%20your%20Player%20profile.");
    }

    return Results.Redirect("/");
});

//
// SESSION KEEP-ALIVE
//
// This endpoint is intentionally handled by the browser.
//
// The browser sends the authentication cookie with this request.
// Cookie authentication can therefore validate the current session
// and, because SlidingExpiration is enabled, renew it when appropriate.
//
app.MapPost("/account/session", async (
    HttpContext httpContext) =>
{
    if (httpContext.User.Identity?.IsAuthenticated != true)
    {
        return Results.Unauthorized();
    }

    return Results.Ok(new
    {
        authenticated = true
    });
});

//
// LOGOUT
//
app.MapPost("/account/logout", async (
    HttpContext httpContext,
    UserApiTokenStore tokenStore) =>
{
    //
    // Remove the stored API tokens so they do not outlive the
    // web authentication session.
    //
    await tokenStore.DeleteTokenAsync();

    await httpContext.SignOutAsync(
        CookieAuthenticationDefaults.AuthenticationScheme);

    return Results.Redirect("/login");
});

//
// Blazor
//
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
