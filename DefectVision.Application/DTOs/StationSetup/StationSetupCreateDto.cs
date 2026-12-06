using System.ComponentModel.DataAnnotations;

namespace DefectVision.Application.DTOs.StationSetup;

public class StationSetupCreateDto
{
    [Required]
    [MaxLength(100)]
    public string StationName { get; set; } = string.Empty;

    [Required]
    [MaxLength(20)]
    public string AccentColor { get; set; } = string.Empty;

    public int SortOrder { get; set; }
    public bool IsActive { get; set; } = true;
}
