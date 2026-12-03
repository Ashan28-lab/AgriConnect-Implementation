using System.ComponentModel.DataAnnotations;

namespace AgriConnect.SupplierService.DTOs;

public class QuotationCreateDto
{
    public Guid SupplierId { get; set; }

    public Guid SupplyRequestId { get; set; }

    [Range(0.01, 1000000)]
    
    public decimal UnitPrice { get; set; }

    [Range(0.01, 1000000)]
    

    public decimal AvailableQuantity { get; set; }

    [Required]
    [StringLength(30)]
    public string Unit { get; set; } = string.Empty;

    public DateTime EstimatedDeliveryDate { get; set; }

    public DateTime ValidUntilUtc { get; set; }

    [StringLength(500)]
    public string Notes { get; set; } = string.Empty;
}