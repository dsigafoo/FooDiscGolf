using FooDiscGolf.Api.Data;
using FooDiscGolf.Api.DTOs;
using Microsoft.EntityFrameworkCore;

namespace FooDiscGolf.Api.Services;

public class CourseService : ICourseService
{
    private readonly AppDbContext _context;

    public CourseService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<CourseDto>> GetAllAsync()
    {
        return await _context.Courses
            .AsNoTracking()
            .OrderBy(c => c.Name)
            .Select(c => new CourseDto
            {
                Id = c.Id,
                Name = c.Name,
                Location = c.Location,
                Description = c.Description,
                NumberOfHoles = c.NumberOfHoles,
                CreatedDate = c.CreatedDate
            })
            .ToListAsync();
    }
}