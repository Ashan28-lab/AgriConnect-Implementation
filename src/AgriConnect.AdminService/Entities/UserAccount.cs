using System.ComponentModel.DataAnnotations;

namespace AgriConnect.AdminService.Entities;

public class UserAccount
{
    public Guid Id { get; set; } = Guid.NewGuid();

    // Reference to the user's ID in the relevant service
    public Guid PlatformUserId { get; set; }

    [Required]
    [StringLength(120)]
    public string FullName { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    [StringLength(150)]
    public string Email { get; set; } = string.Empty;

    [Required]
    [StringLength(30)]
    public string Role { get; set; } = string.Empty;

    [Required]
    [StringLength(30)]
    public string Status { get; set; } = "Active";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

    public DateTime? UpdatedAtUtc { get; set; }
}