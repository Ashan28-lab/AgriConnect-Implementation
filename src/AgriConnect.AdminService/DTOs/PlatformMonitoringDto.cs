namespace AgriConnect.AdminService.DTOs;

public class PlatformMonitoringDto
{
    public DateTime GeneratedAtUtc { get; set; } = DateTime.UtcNow;

    public bool FarmerServiceAvailable { get; set; }

    public bool SupplierServiceAvailable { get; set; }

    public bool OfficerServiceAvailable { get; set; }

    public List<ServiceHealthDto> Services { get; set; } = new();

    public List<PlatformActivityDto> RecentActivities { get; set; } = new();
}