using System.ComponentModel.DataAnnotations;

namespace DefectVision.Application.DTOs.Role;

public class CreateRoleDto
{
    [Required]
    public string RoleName { get; set; } = string.Empty;
}
