namespace AgriConnect.AdminService.DTOs;

public class PlatformUserDto
{
    public Guid PlatformUserId { get; set; }

    public string FullName { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public string Role { get; set; } = string.Empty;

    public string Status { get; set; } = "Unknown";

    public string SourceService { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; }
}