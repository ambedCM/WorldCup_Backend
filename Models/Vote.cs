namespace backend.Models;

public class Vote
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public int TeamId { get; set; }
    public DateTime VotedAt { get; set; } = DateTime.UtcNow;

    public User? User { get; set; }
    public Team? Team { get; set; }
}
