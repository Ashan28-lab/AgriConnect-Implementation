namespace AgriConnect.AdminService.DTOs;

public class RemoteOrderDto
{
    public Guid Id { get; set; }
    public Guid FarmerId { get; set; }
    public Guid SupplyRequestId { get; set; }
    public Guid SelectedQuotationId { get; set; }
    public Guid SupplierId { get; set; }
    public decimal Quantity { get; set; }
    public string Unit { get; set; } = string.Empty;
    public decimal UnitPrice { get; set; }
    public decimal TotalAmount { get; set; }
    public string DeliveryLocation { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public DateTime CreatedAtUtc { get; set; }
}