namespace backend.DTOs;

using System.ComponentModel.DataAnnotations;

public class VoteDto
{
    [Required]
    public int TeamId { get; set; }
}
