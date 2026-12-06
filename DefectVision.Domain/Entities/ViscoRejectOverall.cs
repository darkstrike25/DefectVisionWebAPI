using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DefectVision.Domain.Entities;

[Table("UGP_IFX_VISCO_Rejects_Overall")]
public class ViscoRejectOverall
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }

    [Column("ProdDate", TypeName = "date")]
    public DateTime ProdDate { get; set; }

    [Required]
    [MaxLength(100)]
    [Column("USMDevice")]
    public string USMDevice { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    [Column("MESLotID")]
    public string MESLotID { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    [Column("StripID")]
    public string StripID { get; set; } = string.Empty;

    [Column("StripX")]
    public int StripX { get; set; }

    [Column("StripY")]
    public int StripY { get; set; }

    [Column("MachineRejectCode")]
    public int MachineRejectCode { get; set; }

    [Required]
    [MaxLength(50)]
    [Column("UserRejectCode")]
    public string UserRejectCode { get; set; } = string.Empty;

    [Column("TA Yield Loss %", TypeName = "decimal(24, 18)")]
    public decimal? TAYieldLossPct { get; set; }

    [Column("Yield %", TypeName = "decimal(24, 18)")]
    public decimal? YieldPct { get; set; }
}
