using System.ComponentModel.DataAnnotations;

namespace DefectVision.Application.DTOs.RejectCodeSetup;

public class RejectCodeSetupUpdateDto : RejectCodeSetupCreateDto
{
    [Required]
    public int Id { get; set; }
}
