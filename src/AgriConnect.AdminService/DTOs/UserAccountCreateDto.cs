using System.ComponentModel.DataAnnotations;

namespace AgriConnect.AdminService.DTOs;

public class UserAccountCreateDto
{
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
}