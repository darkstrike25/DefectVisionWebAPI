using DefectVision.Application.DTOs.Auth;

namespace DefectVision.Application.Interfaces;

public interface IUserService
{
    Task<IEnumerable<UserDto>> GetAllUsersAsync();
    Task<UserDto> GetUserByIdAsync(int userId);
    Task UpdateUserAsync(int userId, UpdateUserDto dto);
    Task DeleteUserAsync(int userId);
}
