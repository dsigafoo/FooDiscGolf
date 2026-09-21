using FooDiscGolf.Api.DTOs;
using FooDiscGolf.Api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FooDiscGolf.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class DiscsController : ControllerBase
{
    private readonly IDiscService _discService;

    public DiscsController(IDiscService discService)
    {
        _discService = discService;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<DiscDto>>> GetAll(
    [FromQuery] int playerId)
    {
        var discs = await _discService.GetAllAsync(playerId);

        return Ok(discs);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<DiscDto>> GetById(int id, int playerId)
    {
        var disc = await _discService.GetByIdAsync(id, playerId);

        if (disc is null)
        {
            return NotFound(new
            {
                message = $"Disc with ID {id} was not found."
            });
        }

        return Ok(disc);
    }

    [HttpPost]
    public async Task<IActionResult> Create(
    [FromBody] CreateDiscRequest request)
    {
        try
        {
            var disc = new Disc
            {
                PlayerId = request.PlayerId,
                DiscCatalogId = request.DiscCatalogId
            };

            var createdDisc = await _discService.CreateAsync(disc);

            return CreatedAtAction(
                nameof(GetById),
                new
                {
                    id = createdDisc.Id,
                    playerId = createdDisc.PlayerId
                },
                createdDisc);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new
            {
                message = ex.Message
            });
        }
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, int playerId)
    {
        var deleted = await _discService.DeleteAsync(id, playerId);

        if (!deleted)
        {
            return NotFound(new
            {
                message = $"Disc with ID {id} was not found."
            });
        }

        return NoContent();
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(
        int id,
        [FromQuery] int playerId,
        [FromBody] UpdateDiscRequest request)
    {
        try
        {
            var updatedDisc =
                await _discService.UpdateAsync(id, playerId, request);

            if (updatedDisc is null)
            {
                return NotFound(new
                {
                    message = $"Disc with ID {id} was not found."
                });
            }

            return Ok(updatedDisc);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new
            {
                message = ex.Message
            });
        }
    }
}