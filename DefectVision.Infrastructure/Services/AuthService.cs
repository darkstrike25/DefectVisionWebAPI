using DefectVision.Application.DTOs.Auth;
using DefectVision.Application.Interfaces;
using DefectVision.Domain.Entities;
using DefectVision.Domain.Enums;
using DefectVision.Infrastructure.Persistence;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace DefectVision.Infrastructure.Services;

public class AuthService : IAuthService
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly SignInManager<ApplicationUser> _signInManager;
    private readonly IConfiguration _configuration;
    private readonly DefectVisionDbContext _context;
    private readonly RoleManager<ApplicationRole> _roleManager;

    public AuthService(
        UserManager<ApplicationUser> userManager,
        SignInManager<ApplicationUser> signInManager,
        IConfiguration configuration,
        DefectVisionDbContext context,
        RoleManager<ApplicationRole> roleManager)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _configuration = configuration;
        _context = context;
        _roleManager = roleManager;
    }

    public async Task<UserDto> LoginAsync(LoginDto loginDto)
    {
        var user = await _userManager.FindByNameAsync(loginDto.Username);
        if (user == null)
            throw new Exception("Invalid username or password");

        var result = await _signInManager.CheckPasswordSignInAsync(user, loginDto.Password, false);
        if (!result.Succeeded)
            throw new Exception("Invalid username or password");

        if (user.Status != UserStatus.Active)
            throw new Exception($"User account is {user.Status}");

        var roles = await _userManager.GetRolesAsync(user);
        var token = await GenerateJwtTokenAsync(user, roles);

        return new UserDto
        {
            Id = user.Id,
            Username = user.UserName!,
            Email = user.Email!,
            Status = user.Status.ToString(),
            CreatedAt = user.CreatedAt,
            Token = token,
            Role = roles.Count > 0 ? roles[0] : null
        };
    }

    public async Task<UserDto> RegisterAsync(RegisterDto registerDto)
    {
        var roleToAssign = string.IsNullOrWhiteSpace(registerDto.Role) ? "User" : registerDto.Role.Trim();
        if (!await _roleManager.RoleExistsAsync(roleToAssign))
            throw new Exception($"Role '{roleToAssign}' does not exist.");

        var user = new ApplicationUser
        {
            UserName = registerDto.Username,
            Email = registerDto.Email,
            Status = UserStatus.Active,
            CreatedAt = DateTime.UtcNow
        };

        var result = await _userManager.CreateAsync(user, registerDto.Password);
        if (!result.Succeeded)
        {
            var errors = string.Join(", ", result.Errors.Select(e => e.Description));
            throw new Exception($"Registration failed: {errors}");
        }

        var roleResult = await _userManager.AddToRoleAsync(user, roleToAssign);
        if (!roleResult.Succeeded)
        {
            var errors = string.Join(", ", roleResult.Errors.Select(e => e.Description));
            throw new Exception($"Role assignment failed: {errors}");
        }

        return new UserDto
        {
            Id = user.Id,
            Username = user.UserName,
            Email = user.Email,
            Status = user.Status.ToString(),
            CreatedAt = user.CreatedAt,
            Role = roleToAssign
        };
    }

    public async Task<bool> ResetPasswordAsync(ResetPasswordDto resetPasswordDto)
    {
        var user = await _userManager.FindByNameAsync(resetPasswordDto.Username);
        if (user == null)
            throw new Exception("User not found");

        if (!string.Equals(user.Email, resetPasswordDto.Email, StringComparison.OrdinalIgnoreCase))
            throw new Exception("Email provided does not match the user's registered email");

        var token = await _userManager.GeneratePasswordResetTokenAsync(user);
        var result = await _userManager.ResetPasswordAsync(user, token, resetPasswordDto.NewPassword);

        if (!result.Succeeded)
        {
            var errors = string.Join(", ", result.Errors.Select(e => e.Description));
            throw new Exception($"Password reset failed: {errors}");
        }

        return true;
    }

    public async Task<(string UserId, IList<string> Roles)> UpdateRolesAsync(UpdateRolesDto dto)
    {
        var user = await _userManager.FindByIdAsync(dto.UserId.ToString());
        if (user == null)
            throw new KeyNotFoundException("User not found");

        foreach (var roleName in dto.Roles)
        {
            if (!await _roleManager.RoleExistsAsync(roleName))
                throw new InvalidOperationException($"Role '{roleName}' does not exist.");
        }

        var currentRoles = await _userManager.GetRolesAsync(user);

        var rolesToAdd = dto.Roles.Except(currentRoles, StringComparer.OrdinalIgnoreCase).ToList();
        if (rolesToAdd.Any())
        {
            var addResult = await _userManager.AddToRolesAsync(user, rolesToAdd);
            if (!addResult.Succeeded)
            {
                var errors = string.Join(", ", addResult.Errors.Select(e => e.Description));
                throw new InvalidOperationException($"Failed to add roles: {errors}");
            }
        }

        var rolesToRemove = currentRoles.Except(dto.Roles, StringComparer.OrdinalIgnoreCase).ToList();
        if (rolesToRemove.Any())
        {
            var removeResult = await _userManager.RemoveFromRolesAsync(user, rolesToRemove);
            if (!removeResult.Succeeded)
            {
                var errors = string.Join(", ", removeResult.Errors.Select(e => e.Description));
                throw new InvalidOperationException($"Failed to remove roles: {errors}");
            }
        }

        var updatedRoles = await _userManager.GetRolesAsync(user);
        return (user.Id.ToString(), updatedRoles);
    }

    private async Task<string> GenerateJwtTokenAsync(ApplicationUser user, IList<string> roles)
    {
        var jwtKey = _configuration["Jwt:Key"];
        var jwtIssuer = _configuration["Jwt:Issuer"];
        var jwtAudience = _configuration["Jwt:Audience"];

        if (string.IsNullOrEmpty(jwtKey))
            throw new Exception("JWT Key is not configured");

        var claims = new List<Claim>
        {
            new Claim(JwtRegisteredClaimNames.Sub, user.UserName!),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString())
        };

        var allPermissions = new HashSet<string>();

        foreach (var roleName in roles)
        {
            claims.Add(new Claim(ClaimTypes.Role, roleName));

            var role = await _roleManager.FindByNameAsync(roleName);
            if (role != null)
            {
                var rolePermissions = await _context.RolePermissions
                    .Include(rp => rp.Permission)
                    .Where(rp => rp.RoleId == role.Id)
                    .Select(rp => $"{rp.Permission.ModuleName.ToUpper()}_{rp.Permission.Action.ToUpper()}")
                    .ToListAsync();

                foreach (var perm in rolePermissions)
                {
                    allPermissions.Add(perm);
                }
            }
        }

        if (allPermissions.Any())
        {
            claims.Add(new Claim("Permissions", string.Join(",", allPermissions)));
        }

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: jwtIssuer,
            audience: jwtAudience,
            claims: claims,
            expires: DateTime.UtcNow.AddDays(1),
            signingCredentials: creds
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
