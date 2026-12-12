namespace AgriConnect.AdminService.DTOs;

public class RemoteCropListingDto
{
    public Guid Id { get; set; }
    public Guid FarmerId { get; set; }
    public string CropName { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal QuantityAvailable { get; set; }
    public string Unit { get; set; } = string.Empty;
    public decimal PricePerUnit { get; set; }
    public string Location { get; set; } = string.Empty;
    public DateTime HarvestDate { get; set; }
    public string Status { get; set; } = string.Empty;
    public DateTime CreatedAtUtc { get; set; }
}