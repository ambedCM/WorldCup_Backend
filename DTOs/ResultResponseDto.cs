namespace backend.DTOs;

public class ResultResponseDto
{
    public int TeamId { get; set; }
    public string TeamName { get; set; } = string.Empty;
    public int Votes { get; set; }
}
