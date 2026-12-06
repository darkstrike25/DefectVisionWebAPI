namespace DefectVision.Application.DTOs.RejectCodeSetup;

public class RejectCodeSetupDto
{
    public int Id { get; set; }
    public int StationSetupId { get; set; }
    public string StationName { get; set; } = string.Empty;
    public int? MachineRejectCode { get; set; }
    public string UserRejectCode { get; set; } = string.Empty;
    public string DisplayLabel { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int SortOrder { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}
