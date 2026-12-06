using System.ComponentModel.DataAnnotations;

namespace DefectVision.Application.DTOs.Role;

public class AssignPermissionsDto
{
    [Required]
    public string RoleName { get; set; } = string.Empty;

    public List<string> Permissions { get; set; } = new();
}
