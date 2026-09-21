using FooDiscGolf.Api.DTOs;

namespace FooDiscGolf.Api.Services;

public interface IDiscCatalogService
{
    Task<IReadOnlyList<DiscCatalogDto>> GetAllAsync();

    Task<DiscCatalogDto?> GetByIdAsync(int id);

    Task<DiscCatalogDetailDto?> GetDetailAsync(int id);
}