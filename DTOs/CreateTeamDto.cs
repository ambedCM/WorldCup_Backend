namespace backend.DTOs;

using System.ComponentModel.DataAnnotations;

public class CreateTeamDto
{
    [Required]
    public string TeamName { get; set; } = string.Empty;

    public string FlagUrl { get; set; } = string.Empty;
}
