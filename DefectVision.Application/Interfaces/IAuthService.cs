using DefectVision.Application.DTOs.Auth;

namespace DefectVision.Application.Interfaces;

public interface IAuthService
{
    Task<UserDto> LoginAsync(LoginDto loginDto);
    Task<UserDto> RegisterAsync(RegisterDto registerDto);
    Task<bool> ResetPasswordAsync(ResetPasswordDto resetPasswordDto);
    Task<(string UserId, IList<string> Roles)> UpdateRolesAsync(UpdateRolesDto dto);
}
