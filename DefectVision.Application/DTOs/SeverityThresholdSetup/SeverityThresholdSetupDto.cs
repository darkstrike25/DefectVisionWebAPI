namespace DefectVision.Application.DTOs.SeverityThresholdSetup;

public class SeverityThresholdSetupDto
{
    public int Id { get; set; }
    public string ThresholdGroup { get; set; } = string.Empty;
    public string LevelName { get; set; } = string.Empty;
    public decimal MinValue { get; set; }
    public decimal? MaxValue { get; set; }
    public string ColorHex { get; set; } = string.Empty;
    public int SortOrder { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}
