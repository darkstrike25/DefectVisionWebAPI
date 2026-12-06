using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DefectVision.Domain.Entities;

public class AuditLog
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int AuditLogID { get; set; }

    public int? UserID { get; set; }

    [Required]
    [Column(TypeName = "varchar(50)")]
    public string ActionType { get; set; } = string.Empty;

    [Required]
    [Column(TypeName = "varchar(100)")]
    public string EntityName { get; set; } = string.Empty;

    [Column(TypeName = "varchar(50)")]
    public string EntityID { get; set; } = string.Empty;

    public string? OldValue { get; set; }
    public string? NewValue { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
