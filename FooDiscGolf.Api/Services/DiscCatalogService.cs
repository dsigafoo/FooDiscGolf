using FooDiscGolf.Api.DTOs;
using FooDiscGolf.Api.Data;
using Microsoft.EntityFrameworkCore;

namespace FooDiscGolf.Api.Services;

public class DiscCatalogService : IDiscCatalogService
{
    private readonly AppDbContext _context;
    private readonly IDiscItService _discItService;

    public DiscCatalogService(
        AppDbContext context,
        IDiscItService discItService)
    {
        _context = context;
        _discItService = discItService;
    }

    public async Task<IReadOnlyList<DiscCatalogDto>> GetAllAsync()
    {
        return await _context.DiscCatalog
            .AsNoTracking()
            .OrderBy(d => d.Manufacturer)
            .ThenBy(d => d.Name)
            .Select(d => new DiscCatalogDto
            {
                Id = d.Id,
                Manufacturer = d.Manufacturer,
                Name = d.Name,
                Category = d.Category,
                Speed = d.Speed,
                Glide = d.Glide,
                Turn = d.Turn,
                Fade = d.Fade
            })
            .ToListAsync();
    }
    public async Task<DiscCatalogDto?> GetByIdAsync(int id)
    {
        return await _context.DiscCatalog
            .AsNoTracking()
            .Where(d => d.Id == id)
            .Select(d => new DiscCatalogDto
            {
                Id = d.Id,
                Manufacturer = d.Manufacturer,
                Name = d.Name,
                Category = d.Category,
                Speed = d.Speed,
                Glide = d.Glide,
                Turn = d.Turn,
                Fade = d.Fade
            })
            .FirstOrDefaultAsync();
    }

    public async Task<DiscCatalogDetailDto?> GetDetailAsync(int id)
    {
        return await _context.DiscCatalog
            .AsNoTracking()
            .Where(d => d.Id == id)
            .Select(d => new DiscCatalogDetailDto
            {
                Id = d.Id,
                Manufacturer = d.Manufacturer,
                Name = d.Name,
                Category = d.Category,
                Speed = d.Speed,
                Glide = d.Glide,
                Turn = d.Turn,
                Fade = d.Fade,
                Stability = d.Stability,
                Link = d.Link,
                Pic = d.Pic
            })
            .FirstOrDefaultAsync();
    }
}