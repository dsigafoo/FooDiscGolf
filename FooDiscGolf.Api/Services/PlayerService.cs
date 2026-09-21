using FooDiscGolf.Api.Data;
using FooDiscGolf.Api.DTOs;
using FooDiscGolf.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace FooDiscGolf.Api.Services;

public class PlayerService : IPlayerService
{
    private readonly AppDbContext _context;

    public PlayerService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<PlayerDto>> GetAllAsync()
    {
        return await _context.Players
            .AsNoTracking()
            .OrderBy(p => p.LastName)
            .ThenBy(p => p.FirstName)
            .Select(p => new PlayerDto
            {
                Id = p.Id,
                FirstName = p.FirstName,
                LastName = p.LastName,
                Email = p.Email,
                Rating = p.Rating,
                CreatedDate = p.CreatedDate
            })
            .ToListAsync();
    }

    public async Task<PlayerDto?> GetByIdAsync(int id)
    {
        return await _context.Players
            .AsNoTracking()
            .Where(p => p.Id == id)
            .Select(p => new PlayerDto
            {
                Id = p.Id,
                FirstName = p.FirstName,
                LastName = p.LastName,
                Email = p.Email,
                Rating = p.Rating,
                CreatedDate = p.CreatedDate
            })
            .FirstOrDefaultAsync();
    }

    public async Task<PlayerDto?> GetByApplicationUserIdAsync(
        string applicationUserId)
    {
        return await _context.Players
            .AsNoTracking()
            .Where(p => p.ApplicationUserId == applicationUserId)
            .Select(p => new PlayerDto
            {
                Id = p.Id,
                FirstName = p.FirstName,
                LastName = p.LastName,
                Email = p.Email,
                Rating = p.Rating,
                CreatedDate = p.CreatedDate
            })
            .FirstOrDefaultAsync();
    }

    public async Task<PlayerDto> CreateForApplicationUserAsync(
        string applicationUserId,
        string email,
        string firstName,
        string lastName,
        int rating)
    {
        var player = new Player
        {
            ApplicationUserId = applicationUserId,
            Email = email,
            FirstName = firstName,
            LastName = lastName,
            Rating = rating,
            CreatedDate = DateTime.UtcNow
        };

        _context.Players.Add(player);

        await _context.SaveChangesAsync();

        return new PlayerDto
        {
            Id = player.Id,
            FirstName = player.FirstName,
            LastName = player.LastName,
            Email = player.Email,
            Rating = player.Rating,
            CreatedDate = player.CreatedDate
        };
    }
}