namespace backend.Models;

public class ResultSettings
{
    public int Id { get; set; }
    public bool IsResultVisible { get; set; } = false;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}
