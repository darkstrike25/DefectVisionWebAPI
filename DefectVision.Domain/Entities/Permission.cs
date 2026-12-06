using System.ComponentModel.DataAnnotations;

namespace DefectVision.Domain.Entities;

public class Permission
{
    public int Id { get; set; }

    [Required]
    [MaxLength(100)]
    public string ModuleName { get; set; } = string.Empty;

    [Required]
    [MaxLength(50)]
    public string Action { get; set; } = string.Empty;

    public virtual ICollection<RolePermission> RolePermissions { get; set; } = new List<RolePermission>();
}
