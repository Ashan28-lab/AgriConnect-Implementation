namespace AgriConnect.AdminService.DTOs;

public class DashboardSummaryDto
{
    public int TotalFarmers { get; set; }

    public int TotalSuppliers { get; set; }

    public int TotalOfficers { get; set; }

    public int TotalPlatformUsers { get; set; }

    public int TotalSupplyRequests { get; set; }

    public int TotalQuotations { get; set; }

    public int TotalOrders { get; set; }

    public int TotalDeliveries { get; set; }

    public int TotalApprovals { get; set; }

    public int TotalRejections { get; set; }

    public int ActiveServices { get; set; }

    public int UnavailableServices { get; set; }

    public DateTime GeneratedAtUtc { get; set; } = DateTime.UtcNow;
}