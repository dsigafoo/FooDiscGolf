using FooDiscGolf.Api.DTOs;

namespace FooDiscGolf.Api.Services;

public interface IScoreService
{
    Task<ScoreDto> CreateAsync(
        int roundId,
        int holeId,
        int throws);

    Task<ScoreDto?> GetByIdAsync(
        int roundId,
        int id);

    Task<IReadOnlyList<ScoreDto>> GetByRoundIdAsync(int roundId);

    Task<ScoreDto?> UpdateAsync(
        int roundId,
        int scoreId,
        int holeId,
        int throws);

    Task<RoundScoreSummaryDto> GetRoundSummaryAsync(int roundId);
}