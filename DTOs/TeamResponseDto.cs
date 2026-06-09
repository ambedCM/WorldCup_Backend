namespace backend.DTOs;

public class TeamResponseDto
{
    public int Id { get; set; }
    public string TeamName { get; set; } = string.Empty;
    public string FlagUrl { get; set; } = string.Empty;
    public bool IsActive { get; set; }
}
