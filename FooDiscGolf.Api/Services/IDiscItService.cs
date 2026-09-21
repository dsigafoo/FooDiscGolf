using FooDiscGolf.Api.Models;

namespace FooDiscGolf.Api.Services;

public interface IDiscItService
{
    Task<IReadOnlyList<DiscItDisc>> GetAllAsync();
}
