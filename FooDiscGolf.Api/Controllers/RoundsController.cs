using FooDiscGolf.Api.DTOs;
using FooDiscGolf.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FooDiscGolf.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class RoundsController : ControllerBase
{
    private readonly IRoundService _roundService;

    public RoundsController(IRoundService roundService)
    {
        _roundService = roundService;
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateRoundRequest request)
    {
        try
        {
            var round = await _roundService.CreateAsync(
                request.PlayerId,
                request.CourseId,
                request.PlayedDate);

            return CreatedAtAction(
                nameof(GetById),
                new { id = round.Id },
                round);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new
            {
                message = ex.Message
            });
        }
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<RoundDto>>> GetAll(
    [FromQuery] int? playerId)
    {
        var rounds = await _roundService.GetAllAsync(playerId);

        return Ok(rounds);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var round = await _roundService.GetByIdAsync(id);

        if (round is null)
        {
            return NotFound(new
            {
                message = $"Round with ID {id} was not found."
            });
        }

        return Ok(round);
    }

    [HttpGet("current")]
    public async Task<ActionResult<IReadOnlyList<RoundDto>>> GetCurrent(
    [FromQuery] int? playerId)
    {
        var rounds = await _roundService.GetCurrentAsync(playerId);

        return Ok(rounds);
    }

    [HttpPost("{id:int}/complete")]
    public async Task<IActionResult> Complete(int id)
    {
        try
        {
            var round = await _roundService.CompleteAsync(id);

            if (round is null)
            {
                return NotFound(new
                {
                    message = $"Round with ID {id} was not found."
                });
            }

            return Ok(round);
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