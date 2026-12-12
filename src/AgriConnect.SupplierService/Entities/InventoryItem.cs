using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace AgriConnect.SupplierService.Entities;

public class InventoryItem
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid SupplierId { get; set; }

    [Required]
    [StringLength(100)]
    public string ItemName { get; set; } = string.Empty;

    [StringLength(500)]
    public string Description { get; set; } = string.Empty;

    [Range(0, 1000000)]
    [Precision(18, 2)]
    public decimal QuantityAvailable { get; set; }

    [Required]
    [StringLength(30)]
    public string Unit { get; set; } = string.Empty;

    [Range(0, 1000000)]
    [Precision(18, 3)]
    public decimal UnitPrice { get; set; }

    public DateTime LastUpdatedAtUtc { get; set; } = DateTime.UtcNow;
}