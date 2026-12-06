using DefectVision.Application.DTOs.Auth;
using DefectVision.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DefectVision.WebApi.Controllers;

[Route("api/[controller]")]
[ApiController]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    [AllowAnonymous]
    [HttpPost("login")]
    public async Task<ActionResult<UserDto>> Login([FromBody] LoginDto loginDto)
    {
        try
        {
            var userDto = await _authService.LoginAsync(loginDto);
            return Ok(userDto);
        }
        catch (Exception ex)
        {
            return Unauthorized(new { message = ex.Message });
        }
    }

    [Authorize(Roles = "Admin")]
    [Authorize(Policy = "AUTH_ADD")]
    [HttpPost("register")]
    public async Task<ActionResult<UserDto>> Register([FromBody] RegisterDto registerDto)
    {
        try
        {
            var userDto = await _authService.RegisterAsync(registerDto);
            return CreatedAtAction(nameof(Login), new { }, userDto);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [Authorize(Roles = "Admin")]
    [Authorize(Policy = "AUTH_UPDATE")]
    [HttpPost("reset-password")]
    public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordDto resetPasswordDto)
    {
        try
        {
            var result = await _authService.ResetPasswordAsync(resetPasswordDto);
            if (result)
            {
                return Ok(new { message = "Password has been reset successfully." });
            }
            return BadRequest(new { message = "Password reset failed." });
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [Authorize(Roles = "Admin")]
    [Authorize(Policy = "AUTH_UPDATE")]
    [HttpPost("update-roles")]
    public async Task<IActionResult> UpdateRoles([FromBody] UpdateRolesDto dto)
    {
        if (dto == null)
            return BadRequest(new { message = "Request body cannot be null" });

        try
        {
            var (userId, roles) = await _authService.UpdateRolesAsync(dto);
            return Ok(new { UserId = userId, Roles = roles });
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
}
