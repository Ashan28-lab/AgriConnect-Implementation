using System.ComponentModel.DataAnnotations;

namespace AgriConnect.SupplierService.DTOs;

public class DeliveryCreateDto
{
    public Guid SupplierId { get; set; }

    public Guid QuotationId { get; set; }

    public Guid SupplyRequestId { get; set; }

    [Required]
    [StringLength(250)]
    public string DeliveryAddress { get; set; } = string.Empty;
}