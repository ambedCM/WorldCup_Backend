namespace backend.DTOs;

using System.ComponentModel.DataAnnotations;

public class UpdateTeamDto
{
    [Required]
    public string TeamName { get; set; } = string.Empty;

    public string FlagUrl { get; set; } = string.Empty;
    
    public bool IsActive { get; set; } = true;
}
