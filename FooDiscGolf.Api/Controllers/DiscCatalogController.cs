using FooDiscGolf.Api.DTOs;
using FooDiscGolf.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FooDiscGolf.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class DiscCatalogController : ControllerBase
{
    private readonly IDiscCatalogService _discCatalogService;

    public DiscCatalogController(IDiscCatalogService discCatalogService)
    {
        _discCatalogService = discCatalogService;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<DiscCatalogDto>>> GetAll()
    {
        var discs = await _discCatalogService.GetAllAsync();

        return Ok(discs);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<DiscCatalogDto>> GetById(int id)
    {
        var disc = await _discCatalogService.GetByIdAsync(id);

        if (disc is null)
        {
            return NotFound();
        }

        return Ok(disc);
    }

    [HttpGet("{id:int}/detail")]
    public async Task<ActionResult<DiscCatalogDetailDto>> GetDetail(int id)
    {
        var disc = await _discCatalogService.GetDetailAsync(id);

        if (disc is null)
        {
            return NotFound();
        }

        return Ok(disc);
    }
}