using System.ComponentModel.DataAnnotations;

namespace AgriConnect.SupplierService.Entities;

public class IncomingSupplyRequest
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid SupplyRequestId { get; set; }

    public Guid FarmerId { get; set; }

    public Guid SupplierId { get; set; }

    [Required]
    [StringLength(100)]
    public string FarmerName { get; set; } = string.Empty;

    [Required]
    [StringLength(100)]
    public string FarmerRegion { get; set; } = string.Empty;

    [Required]
    [StringLength(100)]
    public string ItemName { get; set; } = string.Empty;

    public decimal Quantity { get; set; }

    [Required]
    [StringLength(30)]
    public string Unit { get; set; } = string.Empty;

    [Required]
    [StringLength(250)]
    public string DeliveryLocation { get; set; } = string.Empty;

    public DateTime PreferredDeliveryDate { get; set; }

    [Required]
    [StringLength(30)]
    public string Status { get; set; } = "Received";

    public DateTime ReceivedAtUtc { get; set; } = DateTime.UtcNow;
}