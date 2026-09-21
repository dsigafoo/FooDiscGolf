using FooDiscGolf.Api.DTOs;
using FooDiscGolf.Api.Models;

public interface IDiscService
{
    Task<IReadOnlyList<DiscDto>> GetAllAsync(int playerId);
    Task<DiscDto?> GetByIdAsync(int id, int playerId);
    Task<DiscDto> CreateAsync(Disc disc);
    Task<DiscDto?> UpdateAsync(int id, int playerId, UpdateDiscRequest request);
    Task<bool> DeleteAsync(int id, int playerId);
}