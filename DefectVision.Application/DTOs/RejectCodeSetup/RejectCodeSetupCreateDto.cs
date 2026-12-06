using System.ComponentModel.DataAnnotations;

namespace DefectVision.Application.DTOs.RejectCodeSetup;

public class RejectCodeSetupCreateDto
{
    [Required]
    public int StationSetupId { get; set; }

    public int? MachineRejectCode { get; set; }

    [Required]
    [MaxLength(50)]
    public string UserRejectCode { get; set; } = string.Empty;

    [Required]
    [MaxLength(200)]
    public string DisplayLabel { get; set; } = string.Empty;

    [Required]
    [MaxLength(250)]
    public string Description { get; set; } = string.Empty;

    public int SortOrder { get; set; }
    public bool IsActive { get; set; } = true;
}
