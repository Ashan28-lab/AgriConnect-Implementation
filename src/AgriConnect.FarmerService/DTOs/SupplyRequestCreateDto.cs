
using System.ComponentModel.DataAnnotations;

namespace AgriConnect.FarmerService.DTOs;

public class SupplyRequestCreateDto
{
    public Guid FarmerId { get; set; }

    [Required]
    [StringLength(100)]
    public string ItemName { get; set; } = string.Empty;

    [Range(0.01, 1000000)]
    public decimal Quantity { get; set; }

    [Required]
    [StringLength(30)]
    public string Unit { get; set; } = string.Empty;

    [Required]
    [StringLength(250)]
    public string DeliveryLocation { get; set; } = string.Empty;

    public DateTime PreferredDeliveryDate { get; set; }
}
