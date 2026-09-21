using FooDiscGolf.Api.Models;
using FooDiscGolf.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace FooDiscGolf.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DiscItController : ControllerBase
{
    private readonly IDiscItService _discItService;

    public DiscItController(IDiscItService discItService)
    {
        _discItService = discItService;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<DiscItDisc>>> GetAll()
    {
        var discs = await _discItService.GetAllAsync();

        return Ok(discs);
    }
}
