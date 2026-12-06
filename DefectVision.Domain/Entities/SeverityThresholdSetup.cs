using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DefectVision.Domain.Entities;

[Table("SeverityThresholdSetup")]
public class SeverityThresholdSetup
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }

    [Required]
    [MaxLength(50)]
    public string ThresholdGroup { get; set; } = string.Empty;

    [Required]
    [MaxLength(50)]
    public string LevelName { get; set; } = string.Empty;

    [Column(TypeName = "decimal(10, 2)")]
    public decimal MinValue { get; set; }

    [Column(TypeName = "decimal(10, 2)")]
    public decimal? MaxValue { get; set; }

    [Required]
    [MaxLength(20)]
    public string ColorHex { get; set; } = string.Empty;

    public int SortOrder { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
}
