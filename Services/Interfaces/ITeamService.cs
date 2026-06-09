namespace backend.Services.Interfaces;

using backend.DTOs;

public interface ITeamService
{
    Task<ApiResponseDto<TeamResponseDto>> AddTeamAsync(CreateTeamDto createTeamDto);
    Task<ApiResponseDto<IEnumerable<TeamResponseDto>>> GetActiveTeamsAsync();
    Task<ApiResponseDto<TeamResponseDto>> UpdateTeamAsync(int id, UpdateTeamDto updateTeamDto);
    Task<ApiResponseDto> DeleteTeamAsync(int id);
}
