using FooDiscGolf.Api.DTOs;
using FooDiscGolf.Api.Models;
using FooDiscGolf.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FooDiscGolf.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/Rounds/{roundId:int}/Scores")]
public class ScoresController : ControllerBase
{
    private readonly IScoreService _scoreService;

    public ScoresController(IScoreService scoreService)
    {
        _scoreService = scoreService;
    }

    [HttpPost]
    public async Task<IActionResult> Create(
        int roundId,
        CreateScoreRequest request)
    {
        try
        {
            var score = await _scoreService.CreateAsync(
                roundId,
                request.HoleId,
                request.Throws);

            return Ok(score);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new
            {
                message = ex.Message
            });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new
            {
                message = ex.Message
            });
        }
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(
    int roundId,
    int id)
    {
        var score = await _scoreService.GetByIdAsync(
            roundId,
            id);

        if (score is null)
        {
            return NotFound(new
            {
                message = $"Score with ID {id} was not found for Round {roundId}."
            });
        }

        return CreatedAtAction(
            nameof(GetById),
            new
            {
                roundId = score.RoundId,
                id = score.Id
            },
            score);
    }

    [HttpGet]
    public async Task<IActionResult> GetByRoundId(int roundId)
    {
        try
        {
            var scores = await _scoreService.GetByRoundIdAsync(roundId);

            return Ok(scores);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new
            {
                message = ex.Message
            });
        }
    }

    [HttpPut("{scoreId}")]
    public async Task<ActionResult<ScoreDto>> Update(
        int roundId,
        int scoreId,
    [FromBody] UpdateScoreRequest request)
    {
        try
        {
            var updatedScore = await _scoreService.UpdateAsync(
                roundId,
                scoreId,
                request.HoleId,
                request.Throws);

            if (updatedScore == null)
            {
                return NotFound();
            }

            return Ok(updatedScore);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpGet("summary")]
    public async Task<ActionResult<RoundScoreSummaryDto>> GetSummary(
    int roundId)
    {
        try
        {
            var summary = await _scoreService.GetRoundSummaryAsync(roundId);

            return Ok(summary);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new
            {
                message = ex.Message
            });
        }
    }
}
