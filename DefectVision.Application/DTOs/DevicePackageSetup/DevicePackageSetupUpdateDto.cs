using System.ComponentModel.DataAnnotations;

namespace DefectVision.Application.DTOs.DevicePackageSetup;

public class DevicePackageSetupUpdateDto : DevicePackageSetupCreateDto
{
    [Required]
    public int Id { get; set; }
}
