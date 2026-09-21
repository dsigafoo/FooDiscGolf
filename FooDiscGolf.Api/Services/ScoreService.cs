using FooDiscGolf.Api.Data;
using FooDiscGolf.Api.DTOs;
using FooDiscGolf.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace FooDiscGolf.Api.Services;

public class ScoreService : IScoreService
{
    private readonly AppDbContext _context;

    public ScoreService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<ScoreDto> CreateAsync(
        int roundId,
        int holeId,
        int throws)
    {
        var round = await _context.Rounds
            .AsNoTracking()
            .FirstOrDefaultAsync(r => r.Id == roundId);

        if (round is null)
        {
            throw new KeyNotFoundException(
                $"Round with ID {roundId} was not found.");
        }

        var hole = await _context.Holes
            .AsNoTracking()
            .FirstOrDefaultAsync(h => h.Id == holeId);

        if (hole is null)
        {
            throw new KeyNotFoundException(
                $"Hole with ID {holeId} was not found.");
        }

        if (hole.CourseId != round.CourseId)
        {
            throw new InvalidOperationException(
                $"Hole with ID {holeId} does not belong to the course for Round {roundId}.");
        }

        var scoreExists = await _context.Scores
            .AnyAsync(s =>
                s.RoundId == roundId &&
                s.HoleId == holeId);

        if (scoreExists)
        {
            throw new InvalidOperationException(
                $"A score already exists for Hole {hole.HoleNumber} in Round {roundId}.");
        }

        var score = new Score
        {
            RoundId = roundId,
            HoleId = holeId,
            Throws = throws
        };

        _context.Scores.Add(score);

        await _context.SaveChangesAsync();

        return new ScoreDto
        {
            Id = score.Id,
            RoundId = score.RoundId,
            HoleId = score.HoleId,
            HoleNumber = hole.HoleNumber,
            Par = hole.Par,
            Distance = hole.Distance,
            Throws = score.Throws
        };
    }

    public async Task<ScoreDto?> GetByIdAsync(
    int roundId,
    int id)
    {
        return await _context.Scores
            .AsNoTracking()
            .Where(s => s.RoundId == roundId && s.Id == id)
            .Select(s => new ScoreDto
            {
                Id = s.Id,
                RoundId = s.RoundId,
                HoleId = s.HoleId,
                HoleNumber = s.Hole.HoleNumber,
                Par = s.Hole.Par,
                Distance = s.Hole.Distance,
                Throws = s.Throws
            })
            .FirstOrDefaultAsync();
    }

    public async Task<IReadOnlyList<ScoreDto>> GetByRoundIdAsync(int roundId)
    {
        var roundExists = await _context.Rounds
            .AnyAsync(r => r.Id == roundId);

        if (!roundExists)
        {
            throw new KeyNotFoundException(
                $"Round with ID {roundId} was not found.");
        }

        return await _context.Scores
            .AsNoTracking()
            .Where(s => s.RoundId == roundId)
            .OrderBy(s => s.Hole.HoleNumber)
            .Select(s => new ScoreDto
            {
                Id = s.Id,
                RoundId = s.RoundId,
                HoleId = s.HoleId,
                HoleNumber = s.Hole.HoleNumber,
                Par = s.Hole.Par,
                Distance = s.Hole.Distance,
                Throws = s.Throws
            })
            .ToListAsync();
    }

    public async Task<ScoreDto?> UpdateAsync(
        int roundId,
        int scoreId,
        int holeId,
        int throws)
    {
        // Strokes must be positive.
        if (throws <= 0)
        {
            throw new ArgumentException("Throws must be greater than 0.");
        }

        // Get the existing score and its round.
        var score = await _context.Scores
            .Include(s => s.Round)
            .FirstOrDefaultAsync(s =>
                s.Id == scoreId &&
                s.RoundId == roundId);

        if (score == null)
        {
            return null;
        }

        // Get the requested hole.
        var hole = await _context.Holes
            .FirstOrDefaultAsync(h => h.Id == holeId);

        if (hole == null)
        {
            throw new ArgumentException("The specified hole does not exist.");
        }

        // Make sure the hole belongs to the course being played.
        if (hole.CourseId != score.Round.CourseId)
        {
            throw new ArgumentException(
                "The specified hole does not belong to the course for this round.");
        }

        // Update the score.
        score.HoleId = holeId;
        score.Throws = throws;

        await _context.SaveChangesAsync();

        return new ScoreDto
        {
            Id = score.Id,
            RoundId = score.RoundId,
            HoleId = score.HoleId,
            HoleNumber = hole.HoleNumber,
            Par = hole.Par,
            Distance = hole.Distance,
            Throws = score.Throws
        };
    }

    public async Task<RoundScoreSummaryDto> GetRoundSummaryAsync(int roundId)
    {
        var round = await _context.Rounds
            .AsNoTracking()
            .FirstOrDefaultAsync(r => r.Id == roundId);

        if (round is null)
        {
            throw new KeyNotFoundException(
                $"Round with ID {roundId} was not found.");
        }

        var scores = await _context.Scores
            .AsNoTracking()
            .Where(s => s.RoundId == roundId)
            .OrderBy(s => s.Hole.HoleNumber)
            .Select(s => new ScoreDto
            {
                Id = s.Id,
                RoundId = s.RoundId,
                HoleId = s.HoleId,
                HoleNumber = s.Hole.HoleNumber,
                Par = s.Hole.Par,
                Distance = s.Hole.Distance,
                Throws = s.Throws
            })
            .ToListAsync();

        var totalHoles = await _context.Holes
            .CountAsync(h => h.CourseId == round.CourseId);

        var completedScores = scores
            .Where(s => s.Throws > 0)
            .ToList();

        var totalThrows = completedScores.Sum(s => s.Throws);
        var totalPar = completedScores.Sum(s => s.Par);

        return new RoundScoreSummaryDto
        {
            RoundId = roundId,
            TotalThrows = totalThrows,
            TotalPar = totalPar,

            // ScoreRelativeToPar is a computed property on
            // RoundScoreSummaryDto (TotalThrows - TotalPar).
            HolesCompleted = completedScores.Count,
            TotalHoles = totalHoles,
            Scores = scores,
            IsCompleted = round.IsCompleted
        };
    }
}