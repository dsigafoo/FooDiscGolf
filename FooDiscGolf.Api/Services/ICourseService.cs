using FooDiscGolf.Api.DTOs;

namespace FooDiscGolf.Api.Services;

public interface ICourseService
{
    Task<IReadOnlyList<CourseDto>> GetAllAsync();
}
