using System.ComponentModel.DataAnnotations;

namespace AgriConnect.AdminService.Entities;

public class AuditLog
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid AdminUserId { get; set; }

    [Required]
    [StringLength(100)]
    public string Action { get; set; } = string.Empty;

    [Required]
    [StringLength(100)]
    public string TargetType { get; set; } = string.Empty;

    public Guid? TargetId { get; set; }

    [StringLength(1000)]
    public string Description { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}