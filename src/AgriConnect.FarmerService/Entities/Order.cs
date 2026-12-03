
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace AgriConnect.FarmerService.Entities;

public class Order
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid FarmerId { get; set; }

    public Guid SupplyRequestId { get; set; }

    // Reference to the selected quotation in Supplier Service
    public Guid SelectedQuotationId { get; set; }

    public Guid SupplierId { get; set; }

    [Range(0.01, 1000000)]
    [Precision(18, 3)]
    public decimal Quantity { get; set; }

    [Required]
    [StringLength(30)]
    public string Unit { get; set; } = string.Empty;

    [Range(0, 1000000)]
    [Precision(18, 2)]
    public decimal UnitPrice { get; set; }

    [Range(0, 100000000)]
     [Precision(18, 2)]
    public decimal TotalAmount { get; set; }

    [Required]
    [StringLength(250)]
    public string DeliveryLocation { get; set; } = string.Empty;

    [Required]
    [StringLength(30)]
    public string Status { get; set; } = "Confirmed";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}
