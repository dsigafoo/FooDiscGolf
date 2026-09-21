using FooDiscGolf.Api.DTOs;
using FooDiscGolf.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace FooDiscGolf.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class PlayersController : ControllerBase
{
    private readonly IPlayerService _playerService;
    private readonly IRoundService _roundService;

    public PlayersController(
        IPlayerService playerService,
        IRoundService roundService)
    {
        _playerService = playerService;
        _roundService = roundService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<PlayerDto>>> GetAll()
    {
        var players = await _playerService.GetAllAsync();

        return Ok(players);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<PlayerDto>> GetById(int id)
    {
        var player = await _playerService.GetByIdAsync(id);

        if (player is null)
        {
            return NotFound();
        }

        return Ok(player);
    }

    [Authorize]
    [HttpGet("me")]
    public async Task<ActionResult<PlayerDto>> GetMe()
    {
        var applicationUserId =
            User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrWhiteSpace(applicationUserId))
        {
            return Unauthorized();
        }

        var player =
            await _playerService.GetByApplicationUserIdAsync(
                applicationUserId);

        if (player is null)
        {
            return NotFound();
        }

        return Ok(player);
    }

    [Authorize]
    [HttpPost("me")]
    public async Task<ActionResult<PlayerDto>> CreateMe(
        [FromBody] CreatePlayerRequest request)
    {
        var applicationUserId =
            User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrWhiteSpace(applicationUserId))
        {
            return Unauthorized();
        }

        var existingPlayer =
            await _playerService.GetByApplicationUserIdAsync(
                applicationUserId);

        if (existingPlayer is not null)
        {
            return Conflict(new
            {
                message = "A Player already exists for this account."
            });
        }

        var player =
            await _playerService.CreateForApplicationUserAsync(
                applicationUserId,
                User.FindFirstValue(ClaimTypes.Email) ?? string.Empty,
                request.FirstName,
                request.LastName,
                request.Rating);

        return CreatedAtAction(
            nameof(GetMe),
            null,
            player);
    }

    [HttpGet("{id}/statistics")]
    public async Task<ActionResult<PlayerStatisticsDto>> GetStatistics(int id)
    {
        var statistics =
            await _roundService.GetPlayerStatisticsAsync(id);

        if (statistics is null)
        {
            return NotFound();
        }

        return Ok(statistics);
    }
}

public record CreatePlayerRequest(
    string FirstName,
    string LastName,
    int Rating);
