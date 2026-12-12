using System.ComponentModel.DataAnnotations;

namespace AgriConnect.SupplierService.Entities;

public class Delivery
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid SupplierId { get; set; }

    public Guid QuotationId { get; set; }

    // Reference to the original Farmer SupplyRequest
    public Guid SupplyRequestId { get; set; }

    [StringLength(100)]
    public string TrackingNumber { get; set; } = string.Empty;

    [Required]
    [StringLength(250)]
    public string DeliveryAddress { get; set; } = string.Empty;

    [Required]
    [StringLength(30)]
    public string Status { get; set; } = "Pending";

    public DateTime? DispatchedAtUtc { get; set; }

    public DateTime? DeliveredAtUtc { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}