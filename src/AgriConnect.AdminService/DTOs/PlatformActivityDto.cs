namespace AgriConnect.AdminService.DTOs;

public class PlatformActivityDto
{
    public string ActivityId { get; set; } = string.Empty;

    public string ActivityType { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public string SourceService { get; set; } = string.Empty;

    public string Status { get; set; } = string.Empty;

    public DateTime? CreatedAtUtc { get; set; }
}