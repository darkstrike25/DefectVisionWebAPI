using System.ComponentModel.DataAnnotations;

namespace DefectVision.Application.DTOs.Auth;

public class ResetPasswordDto
{
    [Required]
    public string Username { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required]
    [MinLength(6)]
    public string NewPassword { get; set; } = string.Empty;
}
