namespace backend.Services.Implementations;

using backend.Data;
using backend.DTOs;
using backend.Models;
using backend.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

public class TeamService : ITeamService
{
    private readonly ApplicationDbContext _context;

    public TeamService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<ApiResponseDto<TeamResponseDto>> AddTeamAsync(CreateTeamDto createTeamDto)
    {
        if (await _context.Teams.AnyAsync(t => t.TeamName == createTeamDto.TeamName))
        {
            return new ApiResponseDto<TeamResponseDto>
            {
                Success = false,
                Message = "Team name already exists."
            };
        }

        var team = new Team
        {
            TeamName = createTeamDto.TeamName,
            FlagUrl = createTeamDto.FlagUrl,
            IsActive = true
        };

        _context.Teams.Add(team);
        await _context.SaveChangesAsync();

        return new ApiResponseDto<TeamResponseDto>
        {
            Success = true,
            Message = "Team added successfully.",
            Data = new TeamResponseDto
            {
                Id = team.Id,
                TeamName = team.TeamName,
                FlagUrl = team.FlagUrl,
                IsActive = team.IsActive
            }
        };
    }

    public async Task<ApiResponseDto<IEnumerable<TeamResponseDto>>> GetActiveTeamsAsync()
    {
        var teams = await _context.Teams
            .Where(t => t.IsActive)
            .Select(t => new TeamResponseDto
            {
                Id = t.Id,
                TeamName = t.TeamName,
                FlagUrl = t.FlagUrl,
                IsActive = t.IsActive
            })
            .ToListAsync();

        return new ApiResponseDto<IEnumerable<TeamResponseDto>>
        {
            Success = true,
            Message = "Teams retrieved successfully.",
            Data = teams
        };
    }

    public async Task<ApiResponseDto<TeamResponseDto>> UpdateTeamAsync(int id, UpdateTeamDto updateTeamDto)
    {
        var team = await _context.Teams.FindAsync(id);

        if (team == null)
        {
            return new ApiResponseDto<TeamResponseDto>
            {
                Success = false,
                Message = "Team not found."
            };
        }

        team.TeamName = updateTeamDto.TeamName;
        team.FlagUrl = updateTeamDto.FlagUrl;
        team.IsActive = updateTeamDto.IsActive;

        await _context.SaveChangesAsync();

        return new ApiResponseDto<TeamResponseDto>
        {
            Success = true,
            Message = "Team updated successfully.",
            Data = new TeamResponseDto
            {
                Id = team.Id,
                TeamName = team.TeamName,
                FlagUrl = team.FlagUrl,
                IsActive = team.IsActive
            }
        };
    }

    public async Task<ApiResponseDto> DeleteTeamAsync(int id)
    {
        var team = await _context.Teams.FindAsync(id);

        if (team == null)
        {
            return new ApiResponseDto
            {
                Success = false,
                Message = "Team not found."
            };
        }

        team.IsActive = false; // Soft delete
        await _context.SaveChangesAsync();

        return new ApiResponseDto
        {
            Success = true,
            Message = "Team deleted successfully."
        };
    }
}
