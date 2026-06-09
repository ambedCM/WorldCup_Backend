namespace backend.Models;

public class Team
{
    public int Id { get; set; }
    public string TeamName { get; set; } = string.Empty;
    public string FlagUrl { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
