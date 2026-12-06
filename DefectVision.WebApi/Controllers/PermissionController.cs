using DefectVision.Application.DTOs.Permission;
using DefectVision.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DefectVision.WebApi.Controllers;

[Route("api/[controller]")]
[ApiController]
public class PermissionController : ControllerBase
{
    private readonly IPermissionService _permissionService;

    public PermissionController(IPermissionService permissionService)
    {
        _permissionService = permissionService;
    }

    [HttpGet]
    [Authorize(Policy = "PERMISSION_VIEW")]
    public async Task<ActionResult<IEnumerable<PermissionDto>>> GetAllPermissions()
    {
        var permissions = await _permissionService.GetAllPermissionsAsync();
        return Ok(permissions);
    }

    [HttpGet("{roleId}/permissions")]
    [Authorize(Policy = "PERMISSION_VIEW")]
    public async Task<ActionResult<IEnumerable<PermissionDto>>> GetPermissionsByRole(int roleId)
    {
        try
        {
            var permissions = await _permissionService.GetPermissionsByRoleIdAsync(roleId);
            return Ok(permissions);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPut("{roleId}/permissions")]
    [Authorize(Roles = "Admin")]
    [Authorize(Policy = "PERMISSION_UPDATE")]
    public async Task<IActionResult> UpdateRolePermissions(int roleId, [FromBody] UpdateRolePermissionsDto dto)
    {
        if (dto == null)
            return BadRequest(new { message = "Request body cannot be null." });

        try
        {
            await _permissionService.UpdateRolePermissionsAsync(roleId, dto);
            return Ok(new { message = $"Permissions for role {roleId} updated successfully." });
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    [Authorize(Policy = "PERMISSION_DELETE")]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            await _permissionService.DeletePermissionAsync(id);
            return NoContent();
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
}
