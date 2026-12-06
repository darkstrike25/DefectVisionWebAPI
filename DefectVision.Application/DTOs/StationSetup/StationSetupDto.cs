namespace DefectVision.Application.DTOs.StationSetup;

public class StationSetupDto
{
    public int Id { get; set; }
    public string StationName { get; set; } = string.Empty;
    public string AccentColor { get; set; } = string.Empty;
    public int SortOrder { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}
