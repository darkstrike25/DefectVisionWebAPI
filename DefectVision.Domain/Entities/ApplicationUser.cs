using DefectVision.Domain.Enums;
using Microsoft.AspNetCore.Identity;

namespace DefectVision.Domain.Entities;

public class ApplicationUser : IdentityUser<int>
{
    public UserStatus Status { get; set; } = UserStatus.Active;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
