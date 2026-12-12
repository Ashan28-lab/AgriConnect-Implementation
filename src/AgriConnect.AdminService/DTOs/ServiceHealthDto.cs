namespace AgriConnect.AdminService.DTOs;

public class ServiceHealthDto
{
    public string ServiceName { get; set; } = string.Empty;

    public string ServiceUrl { get; set; } = string.Empty;

    public string Status { get; set; } = "Unknown";

    public int? HttpStatusCode { get; set; }

    public DateTime CheckedAtUtc { get; set; }

    public string? ErrorMessage { get; set; }
}