namespace backend.Services.Interfaces;

using backend.DTOs;

public interface IVoteService
{
    Task<ApiResponseDto> CastVoteAsync(int userId, VoteDto voteDto);
    Task<ApiResponseDto<VoteResponseDto>> GetMyVoteAsync(int userId);
}
