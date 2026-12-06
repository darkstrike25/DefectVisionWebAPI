using DefectVision.Application.DTOs.Permission;

namespace DefectVision.Application.Interfaces;

public interface IPermissionService
{
    Task<IEnumerable<PermissionDto>> GetPermissionsByRoleIdAsync(int roleId);
    Task UpdateRolePermissionsAsync(int roleId, UpdateRolePermissionsDto dto);
    Task<IEnumerable<PermissionDto>> GetAllPermissionsAsync();
    Task DeletePermissionAsync(int permissionId);
}
