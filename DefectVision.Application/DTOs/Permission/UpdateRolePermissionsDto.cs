using System.ComponentModel.DataAnnotations;

namespace DefectVision.Application.DTOs.Permission;

public class UpdateRolePermissionsDto
{
    [Required]
    public List<int> PermissionIds { get; set; } = new();
}
