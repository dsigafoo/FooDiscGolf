using FooDiscGolf.Api.Data;
using FooDiscGolf.Api.DTOs;
using FooDiscGolf.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace FooDiscGolf.Api.Services;

public class RoundService : IRoundService
{
    private readonly AppDbContext _context;

    public RoundService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<RoundDto>> GetAllAsync(
        int? playerId)
    {
        var query = _context.Rounds
            .AsNoTracking()
            .Where(r => r.IsCompleted);

        if (playerId.HasValue)
        {
            query = query.Where(r => r.PlayerId == playerId.Value);
        }

        return await query
            .Include(r => r.Player)
            .Include(r => r.Course)
            .OrderByDescending(r => r.PlayedDate)
            .Select(r => new RoundDto
            {
                Id = r.Id,
                PlayerId = r.PlayerId,
                PlayerName = r.Player.FirstName + " " + r.Player.LastName,
                CourseId = r.CourseId,
                CourseName = r.Course.Name,
                NumberOfHoles = r.Course.NumberOfHoles,
                PlayedDate = r.PlayedDate,
                StartedAt = r.StartedAt,
                CompletedAt = r.CompletedAt,
                HolesPlayed = r.HolesPlayed,
                IsCompleted = r.IsCompleted,

                TotalThrows = r.Scores
                    .Where(s => s.Throws > 0)
                    .Sum(s => s.Throws),

                TotalPar = r.Scores
                    .Where(s => s.Throws > 0)
                    .Sum(s => s.Hole.Par),

                ScoreRelativeToPar =
                    r.Scores
                        .Where(s => s.Throws > 0)
                        .Sum(s => s.Throws)
                    -
                    r.Scores
                        .Where(s => s.Throws > 0)
                        .Sum(s => s.Hole.Par)
            })
            .ToListAsync();
    }

    public async Task<RoundDto> CreateAsync(
        int playerId,
        int courseId,
        DateTime playedDate)
    {
        var player = await _context.Players
            .FirstOrDefaultAsync(p => p.Id == playerId);

        if (player is null)
        {
            throw new InvalidOperationException(
                $"Player with ID {playerId} was not found.");
        }

        var course = await _context.Courses
            .Include(c => c.Holes)
            .FirstOrDefaultAsync(c => c.Id == courseId);

        if (course is null)
        {
            throw new InvalidOperationException(
                $"Course with ID {courseId} was not found.");
        }

        var round = new Round
        {
            PlayerId = playerId,
            CourseId = courseId,
            PlayedDate = playedDate,
            StartedAt = DateTime.Now,
            IsCompleted = false,
            HolesPlayed = 0
        };

        _context.Rounds.Add(round);

        await _context.SaveChangesAsync();

        foreach (var hole in course.Holes.OrderBy(h => h.HoleNumber))
        {
            round.Scores.Add(new Score
            {
                RoundId = round.Id,
                HoleId = hole.Id,
                Throws = 0
            });
        }

        await _context.SaveChangesAsync();

        return await GetByIdAsync(round.Id)
            ?? throw new InvalidOperationException(
                "The round could not be retrieved after creation.");
    }

    public async Task<RoundDto?> GetByIdAsync(int id)
    {
        return await _context.Rounds
            .AsNoTracking()
            .Where(r => r.Id == id)
            .Include(r => r.Player)
            .Include(r => r.Course)
            .Select(r => new RoundDto
            {
                Id = r.Id,
                PlayerId = r.PlayerId,
                PlayerName = r.Player.FirstName + " " + r.Player.LastName,
                CourseId = r.CourseId,
                CourseName = r.Course.Name,
                NumberOfHoles = r.Course.NumberOfHoles,
                PlayedDate = r.PlayedDate,
                StartedAt = r.StartedAt,
                CompletedAt = r.CompletedAt,
                HolesPlayed = r.HolesPlayed,
                IsCompleted = r.IsCompleted,

                TotalThrows = r.Scores
                    .Where(s => s.Throws > 0)
                    .Sum(s => s.Throws),

                TotalPar = r.Scores
                    .Where(s => s.Throws > 0)
                    .Sum(s => s.Hole.Par),

                ScoreRelativeToPar =
                    r.Scores
                        .Where(s => s.Throws > 0)
                        .Sum(s => s.Throws)
                    -
                    r.Scores
                        .Where(s => s.Throws > 0)
                        .Sum(s => s.Hole.Par)
            })
            .FirstOrDefaultAsync();
    }

    public async Task<IReadOnlyList<RoundDto>> GetCurrentAsync(
        int? playerId)
    {
        var query = _context.Rounds
            .AsNoTracking()
            .Where(r => !r.IsCompleted);

        if (playerId.HasValue)
        {
            query = query.Where(r => r.PlayerId == playerId.Value);
        }

        return await query
            .Include(r => r.Player)
            .Include(r => r.Course)
            .OrderByDescending(r => r.PlayedDate)
            .Select(r => new RoundDto
            {
                Id = r.Id,
                PlayerId = r.PlayerId,
                PlayerName = r.Player.FirstName + " " + r.Player.LastName,
                CourseId = r.CourseId,
                CourseName = r.Course.Name,
                NumberOfHoles = r.Course.NumberOfHoles,
                PlayedDate = r.PlayedDate,
                StartedAt = r.StartedAt,
                CompletedAt = r.CompletedAt,

                HolesPlayed = r.Scores.Count(s => s.Throws > 0),

                IsCompleted = r.IsCompleted,

                TotalThrows = r.Scores
                    .Where(s => s.Throws > 0)
                    .Sum(s => s.Throws),

                TotalPar = r.Scores
                    .Where(s => s.Throws > 0)
                    .Sum(s => s.Hole.Par),

                ScoreRelativeToPar =
                    r.Scores
                        .Where(s => s.Throws > 0)
                        .Sum(s => s.Throws)
                    -
                    r.Scores
                        .Where(s => s.Throws > 0)
                        .Sum(s => s.Hole.Par)
            })
            .ToListAsync();
    }

    public async Task<RoundDto?> CompleteAsync(int id)
    {
        var round = await _context.Rounds
            .Include(r => r.Scores)
            .FirstOrDefaultAsync(r => r.Id == id);

        if (round is null)
        {
            return null;
        }

        if (round.IsCompleted)
        {
            throw new InvalidOperationException(
                $"Round with ID {id} is already completed.");
        }

        round.HolesPlayed = round.Scores
            .Count(s => s.Throws > 0);

        round.CompletedAt = DateTime.Now;
        round.IsCompleted = true;

        await _context.SaveChangesAsync();

        return await GetByIdAsync(id);
    }

    public async Task<PlayerStatisticsDto?> GetPlayerStatisticsAsync(
    int playerId)
    {
        var playerExists = await _context.Players
            .AnyAsync(p => p.Id == playerId);

        if (!playerExists)
        {
            return null;
        }

        var rounds = await _context.Rounds
            .AsNoTracking()
            .Where(r =>
                r.PlayerId == playerId &&
                r.IsCompleted)
            .Select(r => new
            {
                r.CourseId,
                Score =
                    r.Scores
                        .Where(s => s.Throws > 0)
                        .Sum(s => s.Throws)
                    -
                    r.Scores
                        .Where(s => s.Throws > 0)
                        .Sum(s => s.Hole.Par)
            })
            .ToListAsync();

        if (rounds.Count == 0)
        {
            return new PlayerStatisticsDto
            {
                RoundsPlayed = 0,
                AverageScore = 0,
                BestScore = 0,
                CoursesPlayed = 0
            };
        }

        return new PlayerStatisticsDto
        {
            RoundsPlayed = rounds.Count,
            AverageScore = rounds.Average(r => r.Score),
            BestScore = rounds.Min(r => r.Score),
            CoursesPlayed = rounds
                .Select(r => r.CourseId)
                .Distinct()
                .Count()
        };
    }
}