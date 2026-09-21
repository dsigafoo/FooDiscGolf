using FooDiscGolf.Api.Data;
using FooDiscGolf.Api.DTOs;
using FooDiscGolf.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FooDiscGolf.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class CoursesController : ControllerBase
{
    private readonly ICourseService _courseService;
    private readonly ICourseApiService _courseApiService;

    public CoursesController(
        ICourseService courseService,
        ICourseApiService courseApiService)
    {
        _courseService = courseService;
        _courseApiService = courseApiService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<CourseDto>>> GetAll()
    {
        var courses = await _courseService.GetAllAsync();

        return Ok(courses);
    }

    [HttpGet("external")]
    public async Task<IActionResult> GetExternalCourses()
    {
        var response = await _courseApiService.GetCoursesAsync();

        return Ok(response);
    }

    [HttpGet("external/{id}")]
    public async Task<IActionResult> GetExternalCourse(string id)
    {
        var course = await _courseApiService.GetCourseAsync(id);

        return Ok(course);
    }
}