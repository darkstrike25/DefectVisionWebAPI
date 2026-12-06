namespace DefectVision.Application.DTOs.Auth;

public class UpdateRolesDto
{
    public int UserId { get; set; }
    public List<string> Roles { get; set; } = new();
}
