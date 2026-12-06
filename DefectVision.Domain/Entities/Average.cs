using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DefectVision.Domain.Entities;

[Table("Average")]
public class Average
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }

    [Column("reportdate")]
    public int ReportDate { get; set; }

    [Column("ttime")]
    public DateTime TTime { get; set; }

    [Required]
    [MaxLength(100)]
    [Column("lotid")]
    public string LotId { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    [Column("device")]
    public string Device { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    [Column("equip")]
    public string Equip { get; set; } = string.Empty;

    [Required]
    [MaxLength(50)]
    [Column("oper")]
    public string Oper { get; set; } = string.Empty;

    [Required]
    [MaxLength(150)]
    [Column("operdesc")]
    public string OperDesc { get; set; } = string.Empty;

    [Required]
    [MaxLength(50)]
    [Column("code")]
    public string Code { get; set; } = string.Empty;

    [Required]
    [MaxLength(150)]
    [Column("codedesc")]
    public string CodeDesc { get; set; } = string.Empty;

    [Column("operin")]
    public int OperIn { get; set; }

    [Column("qty")]
    public int Qty { get; set; }

    [Column("TA Yield Loss %", TypeName = "decimal(24, 18)")]
    public decimal TAYieldLossPct { get; set; }

    [Column("Yield %", TypeName = "decimal(24, 18)")]
    public decimal YieldPct { get; set; }
}
