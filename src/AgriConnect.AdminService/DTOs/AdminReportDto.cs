namespace AgriConnect.AdminService.DTOs;

public class AdminReportDto
{
    public int TotalUsers { get; set; }

    public int ActiveUsers { get; set; }

    public int InactiveUsers { get; set; }

    public int TotalTransactions { get; set; }

    public DateTime GeneratedAtUtc { get; set; } = DateTime.UtcNow;
}