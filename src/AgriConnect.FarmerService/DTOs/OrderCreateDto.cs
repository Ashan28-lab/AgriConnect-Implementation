
using System.ComponentModel.DataAnnotations;

namespace AgriConnect.FarmerService.DTOs;

public class OrderCreateDto
{
    public Guid FarmerId { get; set; }

    public Guid SupplyRequestId { get; set; }

    public Guid SelectedQuotationId { get; set; }

    [Range(0.01, 1000000)]
    public decimal Quantity { get; set; }

    [Required]
    [StringLength(30)]
    public string Unit { get; set; } = string.Empty;

    [Required]
    [StringLength(250)]
    public string DeliveryLocation { get; set; } = string.Empty;
}
