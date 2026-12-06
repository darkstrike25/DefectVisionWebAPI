using System.ComponentModel.DataAnnotations;

namespace DefectVision.Application.DTOs.SeverityThresholdSetup;

public class SeverityThresholdSetupCreateDto
{
    [Required]
    [MaxLength(50)]
    public string ThresholdGroup { get; set; } = string.Empty;

    [Required]
    [MaxLength(50)]
    public string LevelName { get; set; } = string.Empty;

    public decimal MinValue { get; set; }
    public decimal? MaxValue { get; set; }

    [Required]
    [MaxLength(20)]
    public string ColorHex { get; set; } = string.Empty;

    public int SortOrder { get; set; }
    public bool IsActive { get; set; } = true;
}
