using DefectVision.Domain.Enums;
using System.ComponentModel.DataAnnotations;

namespace DefectVision.Application.DTOs.Auth;

public class UpdateUserDto
{
    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required]
    public string Username { get; set; } = string.Empty;

    [Required]
    public UserStatus Status { get; set; }
}
