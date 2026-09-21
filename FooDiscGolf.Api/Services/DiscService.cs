using FooDiscGolf.Api.Data;
using FooDiscGolf.Api.DTOs;
using FooDiscGolf.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace FooDiscGolf.Api.Services;

public class DiscService : IDiscService
{
    private readonly AppDbContext _context;

    public DiscService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<DiscDto>> GetAllAsync(int playerId)
    {
        return await _context.Discs
            .AsNoTracking()
            .Include(d => d.DiscCatalog)
            .Where(d => d.PlayerId == playerId)
            .OrderBy(d => d.DiscCatalog.Name)
            .Select(d => new DiscDto
            {
                Id = d.Id,
                PlayerId = d.PlayerId,
                DiscCatalogId = d.DiscCatalogId,
                Manufacturer = d.DiscCatalog.Manufacturer,
                Name = d.DiscCatalog.Name,
                Category = d.DiscCatalog.Category,
                Speed = d.DiscCatalog.Speed,
                Glide = d.DiscCatalog.Glide,
                Turn = d.DiscCatalog.Turn,
                Fade = d.DiscCatalog.Fade
            })
            .ToListAsync();
    }

    public async Task<DiscDto?> GetByIdAsync(int id, int playerId)
    {
        return await _context.Discs
            .AsNoTracking()
            .Where(d => d.Id == id && d.PlayerId == playerId)
            .Select(d => new DiscDto
            {
                Id = d.Id,
                PlayerId = d.PlayerId,
                DiscCatalogId = d.DiscCatalogId,
                Manufacturer = d.DiscCatalog.Manufacturer,
                Name = d.DiscCatalog.Name,
                Category = d.DiscCatalog.Category,
                Speed = d.DiscCatalog.Speed,
                Glide = d.DiscCatalog.Glide,
                Turn = d.DiscCatalog.Turn,
                Fade = d.DiscCatalog.Fade
            })
            .FirstOrDefaultAsync();
    }

    public async Task<DiscDto> CreateAsync(Disc disc)
    {
        var catalogDisc = await _context.DiscCatalog
            .AsNoTracking()
            .FirstOrDefaultAsync(d => d.Id == disc.DiscCatalogId);

        if (catalogDisc is null)
        {
            throw new InvalidOperationException(
                $"Disc catalog item with ID {disc.DiscCatalogId} was not found.");
        }

        var playerExists = await _context.Players
            .AnyAsync(p => p.Id == disc.PlayerId);

        if (!playerExists)
        {
            throw new InvalidOperationException(
                $"Player with ID {disc.PlayerId} was not found.");
        }

        _context.Discs.Add(disc);

        await _context.SaveChangesAsync();

        return await _context.Discs
            .AsNoTracking()
            .Where(d => d.Id == disc.Id)
            .Select(d => new DiscDto
            {
                Id = d.Id,
                PlayerId = d.PlayerId,
                DiscCatalogId = d.DiscCatalogId,
                Manufacturer = d.DiscCatalog.Manufacturer,
                Name = d.DiscCatalog.Name,
                Category = d.DiscCatalog.Category,
                Speed = d.DiscCatalog.Speed,
                Glide = d.DiscCatalog.Glide,
                Turn = d.DiscCatalog.Turn,
                Fade = d.DiscCatalog.Fade
            })
            .FirstAsync();
    }

    public async Task<bool> DeleteAsync(int id, int playerId)
{
    var disc = await _context.Discs
        .FirstOrDefaultAsync(d => d.Id == id && d.PlayerId == playerId);

    if (disc is null)
    {
        return false;
    }

    _context.Discs.Remove(disc);

    await _context.SaveChangesAsync();

    return true;
}

    public async Task<DiscDto?> UpdateAsync(
        int id,
        int playerId,
        UpdateDiscRequest request)
    {
        var existingDisc = await _context.Discs
            .FirstOrDefaultAsync(d =>
                d.Id == id &&
                d.PlayerId == playerId);

        if (existingDisc is null)
        {
            return null;
        }

        var catalogDisc = await _context.DiscCatalog
            .AsNoTracking()
            .FirstOrDefaultAsync(d => d.Id == request.DiscCatalogId);

        if (catalogDisc is null)
        {
            throw new InvalidOperationException(
                $"Disc catalog item with ID {request.DiscCatalogId} was not found.");
        }

        existingDisc.DiscCatalogId = request.DiscCatalogId;

        await _context.SaveChangesAsync();

        return await _context.Discs
            .AsNoTracking()
            .Where(d => d.Id == existingDisc.Id)
            .Select(d => new DiscDto
            {
                Id = d.Id,
                PlayerId = d.PlayerId,
                DiscCatalogId = d.DiscCatalogId,
                Manufacturer = d.DiscCatalog.Manufacturer,
                Name = d.DiscCatalog.Name,
                Category = d.DiscCatalog.Category,
                Speed = d.DiscCatalog.Speed,
                Glide = d.DiscCatalog.Glide,
                Turn = d.DiscCatalog.Turn,
                Fade = d.DiscCatalog.Fade
            })
            .FirstAsync();
    }
}