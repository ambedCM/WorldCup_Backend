namespace backend.DTOs;

public class VoteResponseDto
{
    public int TeamId { get; set; }
    public string TeamName { get; set; } = string.Empty;
    public DateTime VotedAt { get; set; }
}
