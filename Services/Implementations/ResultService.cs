namespace backend.Services.Implementations;

using backend.Data;
using backend.DTOs;
using backend.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

public class ResultService : IResultService
{
    private readonly ApplicationDbContext _context;

    public ResultService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<ApiResponseDto> RevealResultsAsync()
    {
        var settings = await _context.ResultSettings.FirstOrDefaultAsync();
        if (settings == null)
        {
            settings = new Models.ResultSettings { Id = 1, IsResultVisible = true, UpdatedAt = DateTime.UtcNow };
            _context.ResultSettings.Add(settings);
        }
        else
        {
            settings.IsResultVisible = true;
            settings.UpdatedAt = DateTime.UtcNow;
        }

        await _context.SaveChangesAsync();

        return new ApiResponseDto { Success = true, Message = "Results revealed." };
    }

    public async Task<ApiResponseDto> HideResultsAsync()
    {
        var settings = await _context.ResultSettings.FirstOrDefaultAsync();
        if (settings == null)
        {
            settings = new Models.ResultSettings { Id = 1, IsResultVisible = false, UpdatedAt = DateTime.UtcNow };
            _context.ResultSettings.Add(settings);
        }
        else
        {
            settings.IsResultVisible = false;
            settings.UpdatedAt = DateTime.UtcNow;
        }

        await _context.SaveChangesAsync();

        return new ApiResponseDto { Success = true, Message = "Results hidden." };
    }

    public async Task<ApiResponseDto<IEnumerable<ResultResponseDto>>> GetResultsAsync()
    {
        var settings = await _context.ResultSettings.FirstOrDefaultAsync();
        if (settings == null || !settings.IsResultVisible)
        {
            return new ApiResponseDto<IEnumerable<ResultResponseDto>>
            {
                Success = false,
                Message = "Results are not available yet."
            };
        }

        var results = await _context.Votes
            .Include(v => v.Team)
            .GroupBy(v => new { v.TeamId, v.Team!.TeamName })
            .Select(g => new ResultResponseDto
            {
                TeamId = g.Key.TeamId,
                TeamName = g.Key.TeamName,
                Votes = g.Count()
            })
            .OrderByDescending(r => r.Votes)
            .ToListAsync();

        return new ApiResponseDto<IEnumerable<ResultResponseDto>>
        {
            Success = true,
            Message = "Results retrieved successfully.",
            Data = results
        };
    }
}
