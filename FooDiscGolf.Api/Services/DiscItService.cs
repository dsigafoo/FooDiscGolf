using System.Net.Http.Json;
using FooDiscGolf.Api.Models;

namespace FooDiscGolf.Api.Services;

public class DiscItService : IDiscItService
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<DiscItService> _logger;

    public DiscItService(
        HttpClient httpClient,
        ILogger<DiscItService> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
    }

    public async Task<IReadOnlyList<DiscItDisc>> GetAllAsync()
    {
        try
        {
            _logger.LogInformation(
                "Calling DiscIt API: {BaseAddress}disc",
                _httpClient.BaseAddress);

            var response = await _httpClient.GetAsync("disc");

            _logger.LogInformation(
                "DiscIt API returned HTTP {StatusCode}",
                (int)response.StatusCode);

            if (!response.IsSuccessStatusCode)
            {
                var errorBody = await response.Content.ReadAsStringAsync();

                _logger.LogError(
                    "DiscIt API request failed. Status: {StatusCode}. Response: {Response}",
                    response.StatusCode,
                    errorBody);

                return new List<DiscItDisc>();
            }

            var discs = await response.Content
                .ReadFromJsonAsync<List<DiscItDisc>>();

            return discs ?? new List<DiscItDisc>();
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Error calling DiscIt API at {BaseAddress}disc",
                _httpClient.BaseAddress);

            return new List<DiscItDisc>();
        }
    }
}
