using System;
namespace AgriConnect.AdminService.DTOs;

public class UserStatusUpdateResponseDto
{
    public Guid PlatformUserId { get; set; }

    public string FullName { get; set; } = string.Empty;

    public string SourceService { get; set; } = string.Empty;

    public string PreviousStatus { get; set; } = string.Empty;

    public string NewStatus { get; set; } = string.Empty;

    public DateTime UpdatedAtUtc { get; set; }
}