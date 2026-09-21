using FooDiscGolf.Api.DTOs;

namespace FooDiscGolf.Api.Services;

public interface IRoundService
{
    Task<IReadOnlyList<RoundDto>> GetAllAsync(
        int? playerId = null);

    Task<RoundDto> CreateAsync(
        int playerId,
        int courseId,
        DateTime playedDate);

    Task<RoundDto?> GetByIdAsync(int id);

    Task<IReadOnlyList<RoundDto>> GetCurrentAsync(
        int? playerId = null);

    Task<RoundDto?> CompleteAsync(int id);

    Task<PlayerStatisticsDto?> GetPlayerStatisticsAsync(int playerId);
}