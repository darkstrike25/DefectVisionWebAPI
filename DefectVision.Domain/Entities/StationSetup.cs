using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DefectVision.Domain.Entities;

[Table("StationSetup")]
public class StationSetup
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }

    [Required]
    [MaxLength(100)]
    public string StationName { get; set; } = string.Empty;

    [Required]
    [MaxLength(20)]
    public string AccentColor { get; set; } = string.Empty;

    public int SortOrder { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }

    public virtual ICollection<RejectCodeSetup> RejectCodes { get; set; } = new List<RejectCodeSetup>();
}
