namespace DefectVision.Application.DTOs.Permission;

public class PermissionDto
{
    public int Id { get; set; }
    public string ModuleName { get; set; } = string.Empty;
    public string Action { get; set; } = string.Empty;
}
