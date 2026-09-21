using FooDiscGolf.Api.Data;
using FooDiscGolf.Api.Models;
using FooDiscGolf.Api.Services;
using Microsoft.AspNetCore.Authentication.BearerToken;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddHttpClient<IDiscItService, DiscItService>(client =>
{
    client.BaseAddress = new Uri("https://discit-api.fly.dev/");
});

builder.Services.AddHttpClient<ICourseApiService, CourseApiService>(client =>
{
    client.BaseAddress = new Uri("https://io.discgolfapi.com/v1/");
});

builder.Services
    .AddIdentityApiEndpoints<ApplicationUser>()
    .AddEntityFrameworkStores<AppDbContext>();

builder.Services.Configure<BearerTokenOptions>(
    IdentityConstants.BearerScheme,
    options =>
    {
        options.BearerTokenExpiration =
            TimeSpan.FromMinutes(30);

        options.RefreshTokenExpiration =
            TimeSpan.FromDays(7);
    });

builder.Services.Configure<IdentityOptions>(options =>
{
    options.SignIn.RequireConfirmedEmail = true;
});

builder.Services.AddScoped<DevelopmentDataSeeder>();
builder.Services.AddScoped<IRoundService, RoundService>();
builder.Services.AddScoped<IScoreService, ScoreService>();
builder.Services.AddScoped<IPlayerService, PlayerService>();
builder.Services.AddScoped<ICourseService, CourseService>();
builder.Services.AddScoped<IDiscService, DiscService>();
builder.Services.AddScoped<IDiscCatalogService, DiscCatalogService>();
builder.Services.AddScoped<IUserApiTokenService, UserApiTokenService>();

builder.Services.AddSingleton<IEmailSender<ApplicationUser>, DevelopmentEmailSender>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen(options =>
{
    options.AddSecurityDefinition(
        "Bearer",
        new Microsoft.OpenApi.Models.OpenApiSecurityScheme
        {
            Name = "Authorization",
            Type = Microsoft.OpenApi.Models.SecuritySchemeType.Http,
            Scheme = "bearer",
            BearerFormat = "JWT",
            In = Microsoft.OpenApi.Models.ParameterLocation.Header,
            Description =
                "Enter a valid bearer token."
        });

    options.AddSecurityRequirement(
        new Microsoft.OpenApi.Models.OpenApiSecurityRequirement
        {
            {
                new Microsoft.OpenApi.Models.OpenApiSecurityScheme
                {
                    Reference =
                        new Microsoft.OpenApi.Models.OpenApiReference
                        {
                            Type =
                                Microsoft.OpenApi.Models.ReferenceType.SecurityScheme,
                            Id = "Bearer"
                        }
                },
                Array.Empty<string>()
            }
        });
});

builder.Services.AddAuthorization();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    using var scope = app.Services.CreateScope();

    var dbContext = scope.ServiceProvider
        .GetRequiredService<AppDbContext>();

    await dbContext.Database.MigrateAsync();

    var seeder = scope.ServiceProvider
        .GetRequiredService<DevelopmentDataSeeder>();

    var configuration = scope.ServiceProvider
        .GetRequiredService<IConfiguration>();

    var playerCount = configuration
        .GetValue<int>("DevelopmentSeed:PlayerCount");

    await seeder.SeedAsync(playerCount);
}

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
else
{
    app.UseExceptionHandler("/error");
}

app.Map("/error", () =>
{
    return Results.Problem(
        statusCode: StatusCodes.Status500InternalServerError,
        title: "An unexpected error occurred.");
});

app.MapIdentityApi<ApplicationUser>();

// Development-only: creates an account and hands back the email-confirmation
// link directly, because no email provider is configured.
if (app.Environment.IsDevelopment())
{
    app.MapPost("/register-development", async (
        RegisterDevelopmentRequest request,
        UserManager<ApplicationUser> userManager,
        IConfiguration configuration) =>
    {
        var user = new ApplicationUser
        {
            UserName = request.Email,
            Email = request.Email
        };

        var result = await userManager.CreateAsync(
            user,
            request.Password);

        if (!result.Succeeded)
        {
            return Results.BadRequest(new
            {
                errors = result.Errors.Select(e => e.Description)
            });
        }

        var code =
            await userManager.GenerateEmailConfirmationTokenAsync(user);

        var encodedCode = Uri.EscapeDataString(code);

        var webBaseUrl =
            configuration["WebApp:BaseUrl"]
            ?? throw new InvalidOperationException(
                "WebApp:BaseUrl is not configured.");

        var confirmationUrl =
            $"{webBaseUrl.TrimEnd('/')}/confirm-email" +
            $"?userId={Uri.EscapeDataString(user.Id)}" +
            $"&code={encodedCode}";

        return Results.Ok(new
        {
            confirmationUrl
        });
    })
    .AllowAnonymous();
}

app.MapGet("/api/confirm-email", async (
    string userId,
    string code,
    UserManager<ApplicationUser> userManager) =>
{
    var user = await userManager.FindByIdAsync(userId);

    if (user is null)
    {
        return Results.NotFound();
    }

    var result = await userManager.ConfirmEmailAsync(
        user,
        code);

    if (!result.Succeeded)
    {
        return Results.BadRequest(new
        {
            errors = result.Errors.Select(e => e.Description)
        });
    }

    return Results.Ok();
})
.AllowAnonymous();

app.MapGet("/api/account/me", (
    ClaimsPrincipal user) =>
{
    var userId =
        user.FindFirstValue(ClaimTypes.NameIdentifier);

    var email =
        user.FindFirstValue(ClaimTypes.Email);

    if (string.IsNullOrWhiteSpace(userId))
    {
        return Results.Unauthorized();
    }

    return Results.Ok(new
    {
        userId,
        email
    });
})
.RequireAuthorization();

app.MapPost("/api/account/token", async (
    HttpContext httpContext,
    IUserApiTokenService tokenService,
    TokenRequest request) =>
{
    var userId =
        httpContext.User.FindFirstValue(
            ClaimTypes.NameIdentifier);

    if (string.IsNullOrWhiteSpace(userId))
    {
        return Results.Unauthorized();
    }

    var existingToken =
        await tokenService.GetAsync(userId);

    if (existingToken is null)
    {
        await tokenService.CreateAsync(
            userId,
            request.AccessToken,
            request.RefreshToken,
            DateTime.UtcNow.AddSeconds(request.ExpiresIn));
    }
    else
    {
        await tokenService.UpdateAsync(
            existingToken,
            request.AccessToken,
            request.RefreshToken,
            DateTime.UtcNow.AddSeconds(request.ExpiresIn));
    }

    return Results.Ok();
})
.RequireAuthorization();

app.MapDelete("/api/account/token", async (
    HttpContext httpContext,
    IUserApiTokenService tokenService) =>
{
    var userId =
        httpContext.User.FindFirstValue(
            ClaimTypes.NameIdentifier);

    if (string.IsNullOrWhiteSpace(userId))
    {
        return Results.Unauthorized();
    }

    await tokenService.DeleteAsync(userId);

    return Results.NoContent();
})
.RequireAuthorization();

app.MapControllers();

app.Run();

public record RegisterDevelopmentRequest(
    string Email,
    string Password);

public record TokenRequest(
    string AccessToken,
    string RefreshToken,
    int ExpiresIn);
