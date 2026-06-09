namespace backend.Controllers;

using backend.DTOs;
using backend.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[Route("api/[controller]")]
[ApiController]
public class TeamsController : ControllerBase
{
    private readonly ITeamService _teamService;

    public TeamsController(ITeamService teamService)
    {
        _teamService = teamService;
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> AddTeam([FromBody] CreateTeamDto createTeamDto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var result = await _teamService.AddTeamAsync(createTeamDto);

        if (!result.Success)
            return BadRequest(result);

        return Ok(result);
    }

    [HttpGet]
    public async Task<IActionResult> GetTeams()
    {
        var result = await _teamService.GetActiveTeamsAsync();
        return Ok(result);
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> UpdateTeam(int id, [FromBody] UpdateTeamDto updateTeamDto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var result = await _teamService.UpdateTeamAsync(id, updateTeamDto);

        if (!result.Success)
            return NotFound(result);

        return Ok(result);
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeleteTeam(int id)
    {
        var result = await _teamService.DeleteTeamAsync(id);

        if (!result.Success)
            return NotFound(result);

        return Ok(result);
    }
}
