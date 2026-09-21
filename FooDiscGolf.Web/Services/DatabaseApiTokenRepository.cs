using FooDiscGolf.Web.Models;
using Microsoft.Data.SqlClient;

namespace FooDiscGolf.Web.Services;

public class DatabaseApiTokenRepository
{
    private readonly IConfiguration _configuration;

    public DatabaseApiTokenRepository(
        IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public async Task<UserApiToken?> GetAsync(
        string applicationUserId)
    {
        var connectionString =
            _configuration.GetConnectionString(
                "DefaultConnection");

        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException(
                "The DefaultConnection connection string is not configured.");
        }

        await using var connection =
            new SqlConnection(connectionString);

        await connection.OpenAsync();

        const string sql = """
            SELECT
                Id,
                ApplicationUserId,
                AccessToken,
                RefreshToken,
                AccessTokenExpiresAt,
                CreatedAt,
                UpdatedAt
            FROM UserApiTokens
            WHERE ApplicationUserId = @ApplicationUserId;
            """;

        await using var command =
            new SqlCommand(sql, connection);

        command.Parameters.AddWithValue(
            "@ApplicationUserId",
            applicationUserId);

        await using var reader =
            await command.ExecuteReaderAsync();

        if (!await reader.ReadAsync())
        {
            return null;
        }

        return new UserApiToken
        {
            Id = reader.GetInt32(
                reader.GetOrdinal("Id")),

            ApplicationUserId = reader.GetString(
                reader.GetOrdinal("ApplicationUserId")),

            AccessToken = reader.GetString(
                reader.GetOrdinal("AccessToken")),

            RefreshToken = reader.GetString(
                reader.GetOrdinal("RefreshToken")),

            AccessTokenExpiresAt = reader.GetDateTime(
                reader.GetOrdinal("AccessTokenExpiresAt")),

            CreatedAt = reader.GetDateTime(
                reader.GetOrdinal("CreatedAt")),

            UpdatedAt = reader.GetDateTime(
                reader.GetOrdinal("UpdatedAt"))
        };
    }
}
