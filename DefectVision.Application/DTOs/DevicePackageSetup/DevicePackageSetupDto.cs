namespace DefectVision.Application.DTOs.DevicePackageSetup;

public class DevicePackageSetupDto
{
    public int Id { get; set; }
    public string DeviceCode { get; set; } = string.Empty;
    public string PackageName { get; set; } = string.Empty;
    public string MatchPatterns { get; set; } = string.Empty;
    public int MaxX { get; set; }
    public int MaxY { get; set; }
    public int TotalUnits { get; set; }
    public int ColsPerPanel { get; set; }
    public int PanelCount { get; set; }
    public bool IsDefault { get; set; }
    public bool IsActive { get; set; }
    public int SortOrder { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}
