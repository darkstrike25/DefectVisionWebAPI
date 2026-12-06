using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DefectVision.Domain.Entities;

[Table("RejectCodeSetup")]
public class RejectCodeSetup
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }

    [ForeignKey(nameof(StationSetup))]
    public int StationSetupId { get; set; }
    public virtual StationSetup? StationSetup { get; set; }

    public int? MachineRejectCode { get; set; }

    [Required]
    [MaxLength(50)]
    public string UserRejectCode { get; set; } = string.Empty;

    [Required]
    [MaxLength(200)]
    public string DisplayLabel { get; set; } = string.Empty;

    [Required]
    [MaxLength(250)]
    public string Description { get; set; } = string.Empty;

    public int SortOrder { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
}
