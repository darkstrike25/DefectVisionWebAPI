using System.ComponentModel.DataAnnotations;

namespace DefectVision.Application.DTOs.DevicePackageSetup;

public class DevicePackageSetupCreateDto
{
    [Required]
    [MaxLength(50)]
    public string DeviceCode { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    public string PackageName { get; set; } = string.Empty;

    [Required]
    [MaxLength(250)]
    public string MatchPatterns { get; set; } = string.Empty;

    [Range(1, 1000)]
    public int MaxX { get; set; }

    [Range(1, 1000)]
    public int MaxY { get; set; }

    [Range(1, 1000000)]
    public int TotalUnits { get; set; }

    [Range(1, 1000)]
    public int ColsPerPanel { get; set; }

    [Range(1, 100)]
    public int PanelCount { get; set; } = 4;

    public bool IsDefault { get; set; }
    public bool IsActive { get; set; } = true;
    public int SortOrder { get; set; }
}
