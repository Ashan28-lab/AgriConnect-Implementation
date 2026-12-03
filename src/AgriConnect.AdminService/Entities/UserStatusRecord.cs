using System.ComponentModel.DataAnnotations;

namespace AgriConnect.AdminService.Entities;

public class UserStatusRecord
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid PlatformUserId { get; set; }

    [Required]
    [StringLength(30)]
    public string PreviousStatus { get; set; } = string.Empty;

    [Required]
    [StringLength(30)]
    public string NewStatus { get; set; } = string.Empty;

    public Guid ChangedByAdminId { get; set; }

    [StringLength(500)]
    public string Reason { get; set; } = string.Empty;

    public DateTime ChangedAtUtc { get; set; } = DateTime.UtcNow;
}