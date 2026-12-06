using DefectVision.Application.DTOs.Role;

namespace DefectVision.Application.Interfaces;

public interface IRoleService
{
    Task<IEnumerable<RoleDto>> GetAllRolesAsync();
    Task<RoleDto> GetRoleByIdAsync(int id);
    Task<RoleDto> CreateRoleAsync(CreateRoleDto createRoleDto);
    Task UpdateRoleAsync(int id, CreateRoleDto roleDto);
    Task DeleteRoleAsync(int id);
    Task AssignPermissionsAsync(AssignPermissionsDto assignPermissionsDto);
    Task<IEnumerable<string>> GetAllPermissionsAsync();
}
