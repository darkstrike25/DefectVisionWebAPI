using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DefectVision.Domain.Entities;

[Table("DevicePackageSetup")]
public class DevicePackageSetup
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }

    [Required]
    [MaxLength(50)]
    public string DeviceCode { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    public string PackageName { get; set; } = string.Empty;

    [Required]
    [MaxLength(250)]
    public string MatchPatterns { get; set; } = string.Empty;

    public int MaxX { get; set; }
    public int MaxY { get; set; }
    public int TotalUnits { get; set; }
    public int ColsPerPanel { get; set; }
    public int PanelCount { get; set; } = 4;
    public bool IsDefault { get; set; }
    public bool IsActive { get; set; } = true;
    public int SortOrder { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
}
