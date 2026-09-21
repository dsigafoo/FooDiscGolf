using FooDiscGolf.Api.Data;
using FooDiscGolf.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace FooDiscGolf.Api.Services;

public class UserApiTokenService : IUserApiTokenService
{
    private readonly AppDbContext _context;

    public UserApiTokenService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<UserApiToken?> GetAsync(
        string applicationUserId)
    {
        return await _context.UserApiTokens
            .FirstOrDefaultAsync(t =>
                t.ApplicationUserId == applicationUserId);
    }

    public async Task<UserApiToken> CreateAsync(
        string applicationUserId,
        string accessToken,
        string refreshToken,
        DateTime accessTokenExpiresAt)
    {
        var now = DateTime.UtcNow;

        var token = new UserApiToken
        {
            ApplicationUserId = applicationUserId,
            AccessToken = accessToken,
            RefreshToken = refreshToken,
            AccessTokenExpiresAt = accessTokenExpiresAt,
            CreatedAt = now,
            UpdatedAt = now
        };

        _context.UserApiTokens.Add(token);

        await _context.SaveChangesAsync();

        return token;
    }

    public async Task UpdateAsync(
        UserApiToken token,
        string accessToken,
        string refreshToken,
        DateTime accessTokenExpiresAt)
    {
        token.AccessToken = accessToken;
        token.RefreshToken = refreshToken;
        token.AccessTokenExpiresAt = accessTokenExpiresAt;
        token.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(
        string applicationUserId)
    {
        var token = await GetAsync(applicationUserId);

        if (token is null)
        {
            return;
        }

        _context.UserApiTokens.Remove(token);

        await _context.SaveChangesAsync();
    }
}
