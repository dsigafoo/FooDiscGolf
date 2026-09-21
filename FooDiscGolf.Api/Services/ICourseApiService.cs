using FooDiscGolf.Api.DTOs;

namespace FooDiscGolf.Api.Services;

public interface ICourseApiService
{
    Task<CourseApiResponse> GetCoursesAsync();

    Task<CourseApiResponse> GetCourseAsync(string id);
}
