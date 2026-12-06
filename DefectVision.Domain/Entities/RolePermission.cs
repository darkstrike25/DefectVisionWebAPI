using System.ComponentModel.DataAnnotations.Schema;

namespace DefectVision.Domain.Entities;

public class RolePermission
{
    public int RoleId { get; set; }

    [ForeignKey(nameof(RoleId))]
    public virtual ApplicationRole Role { get; set; } = null!;

    public int PermissionId { get; set; }

    [ForeignKey(nameof(PermissionId))]
    public virtual Permission Permission { get; set; } = null!;
}
