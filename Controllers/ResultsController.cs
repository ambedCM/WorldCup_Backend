namespace backend.Controllers;

using backend.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[Route("api/[controller]")]
[ApiController]
public class ResultsController : ControllerBase
{
    private readonly IResultService _resultService;

    public ResultsController(IResultService resultService)
    {
        _resultService = resultService;
    }

    [HttpPut("reveal")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> RevealResults()
    {
        var result = await _resultService.RevealResultsAsync();
        return Ok(result);
    }

    [HttpPut("hide")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> HideResults()
    {
        var result = await _resultService.HideResultsAsync();
        return Ok(result);
    }

    [HttpGet]
    public async Task<IActionResult> GetResults()
    {
        var result = await _resultService.GetResultsAsync();

        if (!result.Success)
            return BadRequest(result); // Returning 400 with message when hidden, as per requirements

        return Ok(result.Data);
    }
}
