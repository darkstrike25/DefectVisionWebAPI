using DefectVision.Application.DTOs.Role;
using DefectVision.Application.Interfaces;
using DefectVision.Domain.Entities;
using DefectVision.Infrastructure.Persistence;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace DefectVision.Infrastructure.Services;

public class RoleService : IRoleService
{
    private readonly RoleManager<ApplicationRole> _roleManager;
    private readonly DefectVisionDbContext _context;

    public RoleService(RoleManager<ApplicationRole> roleManager, DefectVisionDbContext context)
    {
        _roleManager = roleManager;
        _context = context;
    }

    public async Task<IEnumerable<RoleDto>> GetAllRolesAsync()
    {
        var roles = await _roleManager.Roles.ToListAsync();
        var roleDtos = new List<RoleDto>();

        foreach (var role in roles)
        {
            var permissions = await _context.RolePermissions
                .Where(rp => rp.RoleId == role.Id)
                .Include(rp => rp.Permission)
                .Select(rp => $"{rp.Permission.ModuleName.ToUpper()}_{rp.Permission.Action.ToUpper()}")
                .ToListAsync();

            roleDtos.Add(new RoleDto
            {
                Id = role.Id,
                Name = role.Name!,
                Permissions = permissions
            });
        }

        return roleDtos;
    }

    public async Task<RoleDto> GetRoleByIdAsync(int id)
    {
        var role = await _roleManager.FindByIdAsync(id.ToString());
        if (role == null)
            throw new KeyNotFoundException("Role not found");

        var permissions = await _context.RolePermissions
            .Where(rp => rp.RoleId == role.Id)
            .Include(rp => rp.Permission)
            .Select(rp => $"{rp.Permission.ModuleName.ToUpper()}_{rp.Permission.Action.ToUpper()}")
            .ToListAsync();

        return new RoleDto
        {
            Id = role.Id,
            Name = role.Name!,
            Permissions = permissions
        };
    }

    public async Task<RoleDto> CreateRoleAsync(CreateRoleDto createRoleDto)
    {
        var role = new ApplicationRole(createRoleDto.RoleName);
        var result = await _roleManager.CreateAsync(role);

        if (!result.Succeeded)
            throw new Exception($"Failed to create role: {string.Join(", ", result.Errors.Select(e => e.Description))}");

        return new RoleDto
        {
            Id = role.Id,
            Name = role.Name!
        };
    }

    public async Task UpdateRoleAsync(int id, CreateRoleDto roleDto)
    {
        var role = await _roleManager.FindByIdAsync(id.ToString());
        if (role == null)
            throw new KeyNotFoundException("Role not found");

        role.Name = roleDto.RoleName;
        var result = await _roleManager.UpdateAsync(role);

        if (!result.Succeeded)
            throw new Exception($"Failed to update role: {string.Join(", ", result.Errors.Select(e => e.Description))}");
    }

    public async Task DeleteRoleAsync(int id)
    {
        var role = await _roleManager.FindByIdAsync(id.ToString());
        if (role == null)
            throw new KeyNotFoundException("Role not found");

        var existingRolePermissions = await _context.RolePermissions
            .Where(rp => rp.RoleId == id)
            .ToListAsync();
        if (existingRolePermissions.Any())
        {
            _context.RolePermissions.RemoveRange(existingRolePermissions);
            await _context.SaveChangesAsync();
        }

        var result = await _roleManager.DeleteAsync(role);
        if (!result.Succeeded)
            throw new Exception($"Failed to delete role: {string.Join(", ", result.Errors.Select(e => e.Description))}");
    }

    public async Task AssignPermissionsAsync(AssignPermissionsDto assignPermissionsDto)
    {
        var role = await _roleManager.FindByNameAsync(assignPermissionsDto.RoleName);
        if (role == null)
            throw new KeyNotFoundException("Role not found");

        var existing = await _context.RolePermissions
            .Where(rp => rp.RoleId == role.Id)
            .ToListAsync();
        _context.RolePermissions.RemoveRange(existing);

        var requested = assignPermissionsDto.Permissions
            .Select(p => p.ToUpperInvariant())
            .ToHashSet();

        var matchingPermissions = await _context.Permissions
            .Where(p => requested.Contains((p.ModuleName + "_" + p.Action).ToUpper()))
            .ToListAsync();

        var toAdd = matchingPermissions.Select(p => new RolePermission
        {
            RoleId = role.Id,
            PermissionId = p.Id
        });

        await _context.RolePermissions.AddRangeAsync(toAdd);
        await _context.SaveChangesAsync();
    }

    public async Task<IEnumerable<string>> GetAllPermissionsAsync()
    {
        return await _context.Permissions
            .Select(p => (p.ModuleName + "_" + p.Action).ToUpper())
            .ToListAsync();
    }
}
