using System.ComponentModel.DataAnnotations;

namespace AgriConnect.SupplierService.DTOs;

public class InventoryItemCreateDto
{
    public Guid SupplierId { get; set; }

    [Required]
    [StringLength(100)]
    public string ItemName { get; set; } = string.Empty;

    [StringLength(500)]
    public string Description { get; set; } = string.Empty;

    [Range(0, 1000000)]
    
    public decimal QuantityAvailable { get; set; }

    [Required]
    [StringLength(30)]
    public string Unit { get; set; } = string.Empty;

    [Range(0, 1000000)]

    
    public decimal UnitPrice { get; set; }
}