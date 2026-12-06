using System.ComponentModel.DataAnnotations;

namespace DefectVision.Application.DTOs.StationSetup;

public class StationSetupUpdateDto : StationSetupCreateDto
{
    [Required]
    public int Id { get; set; }
}
