using FooDiscGolf.Api.Models;

namespace FooDiscGolf.Api.Services;

public interface IUserApiTokenService
{
    Task<UserApiToken?> GetAsync(string applicationUserId);

    Task<UserApiToken> CreateAsync(
        string applicationUserId,
        string accessToken,
        string refreshToken,
        DateTime accessTokenExpiresAt);

    Task UpdateAsync(
        UserApiToken token,
        string accessToken,
        string refreshToken,
        DateTime accessTokenExpiresAt);

    Task DeleteAsync(string applicationUserId);
}
