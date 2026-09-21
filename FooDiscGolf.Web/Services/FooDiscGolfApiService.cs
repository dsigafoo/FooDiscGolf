using FooDiscGolf.Web.Models;

namespace FooDiscGolf.Web.Services;

public class FooDiscGolfApiService
{
    private readonly HttpClient _httpClient;

    public FooDiscGolfApiService(IHttpClientFactory httpClientFactory)
    {
        _httpClient = httpClientFactory.CreateClient("FooDiscGolfApi");
    }

    public async Task<List<Player>> GetPlayersAsync()
    {
        var players = await _httpClient.GetFromJsonAsync<List<Player>>(
            "api/Players");

        return players ?? new List<Player>();
    }

    public async Task<Player?> GetPlayerAsync(int id)
    {
        return await _httpClient.GetFromJsonAsync<Player>(
            $"api/Players/{id}");
    }

    public async Task<PlayerStatistics?> GetPlayerStatisticsAsync(int playerId)
    {
        return await _httpClient.GetFromJsonAsync<PlayerStatistics>(
            $"api/Players/{playerId}/statistics");
    }

    public async Task<List<Course>> GetCoursesAsync()
    {
        var courses = await _httpClient.GetFromJsonAsync<List<Course>>(
            "api/Courses");

        return courses ?? new List<Course>();
    }

    public async Task<List<Round>> GetRoundsAsync(int? playerId = null)
    {
        var url = "api/Rounds";

        if (playerId.HasValue)
        {
            url += $"?playerId={playerId.Value}";
        }

        var rounds = await _httpClient.GetFromJsonAsync<List<Round>>(url);

        return rounds ?? new List<Round>();
    }

    public async Task<List<Round>> GetCurrentRoundsAsync(int? playerId = null)
    {
        var url = "api/Rounds/current";

        if (playerId.HasValue)
        {
            url += $"?playerId={playerId.Value}";
        }

        var rounds = await _httpClient.GetFromJsonAsync<List<Round>>(url);

        return rounds ?? new List<Round>();
    }

    public async Task<RoundScoreSummary?> GetRoundSummaryAsync(int roundId)
    {
        return await _httpClient.GetFromJsonAsync<RoundScoreSummary>(
            $"api/Rounds/{roundId}/Scores/summary");
    }

    public async Task<Score?> UpdateScoreAsync(
        int roundId,
        int scoreId,
        int holeId,
        int strokes)
    {
        var request = new
        {
            HoleId = holeId,
            Throws = strokes
        };

        var response = await _httpClient.PutAsJsonAsync(
            $"api/Rounds/{roundId}/Scores/{scoreId}",
            request);

        response.EnsureSuccessStatusCode();

        return await response.Content.ReadFromJsonAsync<Score>();
    }
        

    public async Task<Round?> CreateRoundAsync(
        int playerId,
        int courseId,
        DateTime playedDate)
    {
        var request = new
        {
            PlayerId = playerId,
            CourseId = courseId,
            PlayedDate = playedDate
        };

        var response = await _httpClient.PostAsJsonAsync(
            "api/Rounds",
            request);

        if (!response.IsSuccessStatusCode)
        {
            var error = await response.Content.ReadFromJsonAsync<ErrorResponse>();

            throw new InvalidOperationException(
                error?.Message ?? "The round could not be created.");
        }

        return await response.Content.ReadFromJsonAsync<Round>();
    }

    public class ErrorResponse
    {
        public string Message { get; set; } = string.Empty;
    }

    public async Task<Round?> CompleteRoundAsync(int roundId)
    {
        var response = await _httpClient.PostAsync(
            $"api/Rounds/{roundId}/complete",
            null);

        if (!response.IsSuccessStatusCode)
        {
            var error = await response.Content.ReadFromJsonAsync<ErrorResponse>();

            throw new InvalidOperationException(
                error?.Message ?? "The round could not be completed.");
        }

        return await response.Content.ReadFromJsonAsync<Round>();
    }

    public async Task<List<Disc>> GetDiscsAsync()
    {
        var discs = await _httpClient.GetFromJsonAsync<List<Disc>>(
            "api/Discs");

        return discs ?? new List<Disc>();
    }

    public async Task<Disc?> CreateDiscAsync(Disc disc)
    {
        var request = new
        {
            PlayerId = disc.PlayerId,
            DiscCatalogId = disc.DiscCatalogId
        };

        var response = await _httpClient.PostAsJsonAsync(
            "api/Discs",
            request);

        response.EnsureSuccessStatusCode();

        return await response.Content.ReadFromJsonAsync<Disc>();
    }

    public async Task DeleteDiscAsync(int id)
    {
        var response = await _httpClient.DeleteAsync(
            $"api/Discs/{id}");

        response.EnsureSuccessStatusCode();
    }

    public async Task<Disc?> UpdateDiscAsync(int id, Disc disc)
    {
        var request = new
        {
            DiscCatalogId = disc.DiscCatalogId
        };

        var response = await _httpClient.PutAsJsonAsync(
            $"api/Discs/{id}?playerId={disc.PlayerId}",
            request);

        if (!response.IsSuccessStatusCode)
        {
            return null;
        }

        return await response.Content.ReadFromJsonAsync<Disc>();
    }

    public async Task<List<Disc>> GetPlayerDiscsAsync(int playerId)
    {
        return await _httpClient.GetFromJsonAsync<List<Disc>>(
            $"api/Discs?playerId={playerId}")
            ?? new List<Disc>();
    }

    public async Task<List<DiscCatalog>> GetDiscCatalogAsync()
    {
        var catalog = await _httpClient.GetFromJsonAsync<List<DiscCatalog>>(
            "api/DiscCatalog");

        return catalog ?? new List<DiscCatalog>();
    }

    public async Task<string?> RegisterAsync(
    string email,
    string password)
    {
        var request = new
        {
            Email = email,
            Password = password
        };

        var response = await _httpClient.PostAsJsonAsync(
            "register-development",
            request);

        if (!response.IsSuccessStatusCode)
        {
            var error = await response.Content.ReadAsStringAsync();

            throw new Exception(
                $"Registration failed ({(int)response.StatusCode}): {error}");
        }

        var result =
            await response.Content
                .ReadFromJsonAsync<RegisterDevelopmentResponse>();

        return result?.ConfirmationUrl;
    }

    private class RegisterDevelopmentResponse
    {
        public string ConfirmationUrl { get; set; } = string.Empty;
    }

    public async Task<bool> ConfirmEmailAsync(
    string userId,
    string code)
    {
        var response = await _httpClient.GetAsync(
            $"api/confirm-email?userId={Uri.EscapeDataString(userId)}&code={Uri.EscapeDataString(code)}");

        return response.IsSuccessStatusCode;
    }

    public async Task<Player?> GetMyPlayerAsync()
    {
        var response = await _httpClient.GetAsync("api/Players/me");

        if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
        {
            return null;
        }

        response.EnsureSuccessStatusCode();

        return await response.Content.ReadFromJsonAsync<Player>();
    }

    public async Task<Player?> CreateMyPlayerAsync(
    string firstName,
    string lastName,
    int rating)
    {
        var request = new
        {
            FirstName = firstName,
            LastName = lastName,
            Rating = rating
        };

        var response = await _httpClient.PostAsJsonAsync(
            "api/Players/me",
            request);

        response.EnsureSuccessStatusCode();

        return await response.Content.ReadFromJsonAsync<Player>();
    }

    public async Task<DiscCatalog?> GetDiscCatalogAsync(int id)
    {
        return await _httpClient.GetFromJsonAsync<DiscCatalog>(
            $"api/DiscCatalog/{id}");
    }

    public async Task<FooDiscGolf.Web.Models.DiscCatalogDetailModel?> GetDiscCatalogDetailAsync(int id)
    {
        return await _httpClient.GetFromJsonAsync<FooDiscGolf.Web.Models.DiscCatalogDetailModel>(
            $"api/DiscCatalog/{id}/detail");
    }
}
