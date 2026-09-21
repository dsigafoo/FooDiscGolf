using FooDiscGolf.Api.DTOs;

namespace FooDiscGolf.Api.Services;

public interface IPlayerService
{
    Task<IReadOnlyList<PlayerDto>> GetAllAsync();

    Task<PlayerDto?> GetByIdAsync(int id);

    Task<PlayerDto?> GetByApplicationUserIdAsync(string applicationUserId);

    Task<PlayerDto> CreateForApplicationUserAsync(
        string applicationUserId,
        string email,
        string firstName,
        string lastName,
        int rating);
}