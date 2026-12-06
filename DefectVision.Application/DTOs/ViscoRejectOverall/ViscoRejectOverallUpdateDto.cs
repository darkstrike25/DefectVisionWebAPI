using System.ComponentModel.DataAnnotations;

namespace DefectVision.Application.DTOs.ViscoRejectOverall;

public class ViscoRejectOverallUpdateDto
{
    [Required]
    public int Id { get; set; }

    [Required]
    public DateTime ProdDate { get; set; }

    [Required]
    [MaxLength(100)]
    public string USMDevice { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    public string MESLotID { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    public string StripID { get; set; } = string.Empty;

    [Required]
    public int StripX { get; set; }

    [Required]
    public int StripY { get; set; }

    [Required]
    public int MachineRejectCode { get; set; }

    [Required]
    [MaxLength(50)]
    public string UserRejectCode { get; set; } = string.Empty;

    public decimal? TAYieldLossPct { get; set; }
    public decimal? YieldPct { get; set; }
}
