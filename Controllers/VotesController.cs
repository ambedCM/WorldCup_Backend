namespace backend.Controllers;

using System.Security.Claims;
using backend.DTOs;
using backend.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class VotesController : ControllerBase
{
    private readonly IVoteService _voteService;

    public VotesController(IVoteService voteService)
    {
        _voteService = voteService;
    }

    [HttpPost]
    public async Task<IActionResult> Vote([FromBody] VoteDto voteDto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(userIdString) || !int.TryParse(userIdString, out int userId))
        {
            return Unauthorized(new ApiResponseDto { Success = false, Message = "Invalid user token." });
        }

        var result = await _voteService.CastVoteAsync(userId, voteDto);

        if (!result.Success)
            return BadRequest(result);

        return Ok(result);
    }

    [HttpGet("my-vote")]
    public async Task<IActionResult> GetMyVote()
    {
        var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(userIdString) || !int.TryParse(userIdString, out int userId))
        {
            return Unauthorized(new ApiResponseDto { Success = false, Message = "Invalid user token." });
        }

        var result = await _voteService.GetMyVoteAsync(userId);

        if (!result.Success)
            return NotFound(result);

        return Ok(result);
    }
}
