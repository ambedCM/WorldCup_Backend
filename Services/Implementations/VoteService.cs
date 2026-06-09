namespace backend.Services.Implementations;

using backend.Data;
using backend.DTOs;
using backend.Models;
using backend.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

public class VoteService : IVoteService
{
    private readonly ApplicationDbContext _context;

    public VoteService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<ApiResponseDto> CastVoteAsync(int userId, VoteDto voteDto)
    {
        var user = await _context.Users.FindAsync(userId);
        if (user == null)
        {
            return new ApiResponseDto { Success = false, Message = "User not found." };
        }

        var team = await _context.Teams.FindAsync(voteDto.TeamId);
        if (team == null || !team.IsActive)
        {
            return new ApiResponseDto { Success = false, Message = "Team not found or inactive." };
        }

        if (await _context.Votes.AnyAsync(v => v.UserId == userId))
        {
            return new ApiResponseDto { Success = false, Message = "You have already voted." };
        }

        var vote = new Vote
        {
            UserId = userId,
            TeamId = voteDto.TeamId
        };

        _context.Votes.Add(vote);
        await _context.SaveChangesAsync();

        return new ApiResponseDto { Success = true, Message = "Vote cast successfully." };
    }

    public async Task<ApiResponseDto<VoteResponseDto>> GetMyVoteAsync(int userId)
    {
        var vote = await _context.Votes
            .Include(v => v.Team)
            .FirstOrDefaultAsync(v => v.UserId == userId);

        if (vote == null)
        {
            return new ApiResponseDto<VoteResponseDto> { Success = false, Message = "You have not voted yet." };
        }

        return new ApiResponseDto<VoteResponseDto>
        {
            Success = true,
            Message = "Vote retrieved successfully.",
            Data = new VoteResponseDto
            {
                TeamId = vote.TeamId,
                TeamName = vote.Team?.TeamName ?? string.Empty,
                VotedAt = vote.VotedAt
            }
        };
    }
}
