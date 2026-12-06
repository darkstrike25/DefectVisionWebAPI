using System.ComponentModel.DataAnnotations;

namespace DefectVision.Application.DTOs.Average;

public class AverageUpdateDto
{
    [Required]
    public int Id { get; set; }

    [Required]
    public int ReportDate { get; set; }

    [Required]
    public DateTime TTime { get; set; }

    [Required]
    [MaxLength(100)]
    public string LotId { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    public string Device { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    public string Equip { get; set; } = string.Empty;

    [Required]
    [MaxLength(50)]
    public string Oper { get; set; } = string.Empty;

    [Required]
    [MaxLength(150)]
    public string OperDesc { get; set; } = string.Empty;

    [Required]
    [MaxLength(50)]
    public string Code { get; set; } = string.Empty;

    [Required]
    [MaxLength(150)]
    public string CodeDesc { get; set; } = string.Empty;

    [Required]
    public int OperIn { get; set; }

    [Required]
    public int Qty { get; set; }

    [Required]
    public decimal TAYieldLossPct { get; set; }

    [Required]
    public decimal YieldPct { get; set; }
}
