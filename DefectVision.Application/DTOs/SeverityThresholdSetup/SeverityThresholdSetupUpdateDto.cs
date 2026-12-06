using System.ComponentModel.DataAnnotations;

namespace DefectVision.Application.DTOs.SeverityThresholdSetup;

public class SeverityThresholdSetupUpdateDto : SeverityThresholdSetupCreateDto
{
    [Required]
    public int Id { get; set; }
}
