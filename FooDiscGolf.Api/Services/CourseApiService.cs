using System.Net.Http.Json;
using FooDiscGolf.Api.DTOs;

namespace FooDiscGolf.Api.Services;

public class CourseApiService : ICourseApiService
{
    private readonly HttpClient _httpClient;

    public CourseApiService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<CourseApiResponse> GetCoursesAsync()
    {
        var result = await _httpClient.GetFromJsonAsync<CourseApiResponse>(
            "courses");

        return result ?? throw new InvalidOperationException(
            "The course API returned an empty response.");
    }

    public async Task<CourseApiResponse> GetCourseAsync(string id)
    {
        var result = await _httpClient.GetFromJsonAsync<CourseApiResponse>(
            $"courses/{id}");

        return result ?? throw new InvalidOperationException(
            "The course API returned an empty response.");
    }
}