using DefectVision.Application.DTOs.Permission;
using DefectVision.Application.Interfaces;
using DefectVision.Domain.Entities;
using DefectVision.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace DefectVision.Infrastructure.Services;

public class PermissionService : IPermissionService
{
    private readonly DefectVisionDbContext _context;

    public PermissionService(DefectVisionDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<PermissionDto>> GetPermissionsByRoleIdAsync(int roleId)
    {
        var roleExists = await _context.Roles.AnyAsync(r => r.Id == roleId);
        if (!roleExists)
            throw new KeyNotFoundException($"Role with ID {roleId} not found.");

        return await _context.RolePermissions
            .Where(rp => rp.RoleId == roleId)
            .Include(rp => rp.Permission)
            .Select(rp => new PermissionDto
            {
                Id = rp.Permission.Id,
                ModuleName = rp.Permission.ModuleName,
                Action = rp.Permission.Action
            })
            .ToListAsync();
    }

    public async Task UpdateRolePermissionsAsync(int roleId, UpdateRolePermissionsDto dto)
    {
        var roleExists = await _context.Roles.AnyAsync(r => r.Id == roleId);
        if (!roleExists)
            throw new KeyNotFoundException($"Role with ID {roleId} not found.");

        var validPermissionIds = await _context.Permissions
            .Where(p => dto.PermissionIds.Contains(p.Id))
            .Select(p => p.Id)
            .ToListAsync();

        var invalidIds = dto.PermissionIds.Except(validPermissionIds).ToList();
        if (invalidIds.Any())
            throw new ArgumentException($"Invalid permission IDs: {string.Join(", ", invalidIds)}");

        var existingRolePermissions = await _context.RolePermissions
            .Where(rp => rp.RoleId == roleId)
            .ToListAsync();

        _context.RolePermissions.RemoveRange(existingRolePermissions);

        var newRolePermissions = dto.PermissionIds.Select(pid => new RolePermission
        {
            RoleId = roleId,
            PermissionId = pid
        }).ToList();

        await _context.RolePermissions.AddRangeAsync(newRolePermissions);
        await _context.SaveChangesAsync();
    }

    public async Task<IEnumerable<PermissionDto>> GetAllPermissionsAsync()
    {
        return await _context.Permissions
            .Select(p => new PermissionDto
            {
                Id = p.Id,
                ModuleName = p.ModuleName,
                Action = p.Action
            })
            .ToListAsync();
    }

    public async Task DeletePermissionAsync(int permissionId)
    {
        var permission = await _context.Permissions.FindAsync(permissionId);
        if (permission == null)
            throw new KeyNotFoundException($"Permission with ID {permissionId} not found.");

        var rolePermissions = await _context.RolePermissions
            .Where(rp => rp.PermissionId == permissionId)
            .ToListAsync();
        if (rolePermissions.Any())
        {
            _context.RolePermissions.RemoveRange(rolePermissions);
        }

        _context.Permissions.Remove(permission);
        await _context.SaveChangesAsync();
    }
}
