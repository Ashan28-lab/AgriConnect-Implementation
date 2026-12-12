namespace AgriConnect.SupplierService.DTOs;

public class IncomingSupplyRequestResponseDto
{
    public Guid Id { get; set; }
    public Guid SupplyRequestId { get; set; }
    public Guid FarmerId { get; set; }
    public Guid SupplierId { get; set; }
    public string FarmerName { get; set; } = string.Empty;
    public string FarmerRegion { get; set; } = string.Empty;
    public string ItemName { get; set; } = string.Empty;
    public decimal Quantity { get; set; }
    public string Unit { get; set; } = string.Empty;
    public string DeliveryLocation { get; set; } = string.Empty;
    public DateTime PreferredDeliveryDate { get; set; }
    public string Status { get; set; } = string.Empty;
    public DateTime ReceivedAtUtc { get; set; }
}