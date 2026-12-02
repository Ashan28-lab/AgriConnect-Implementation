using System.ComponentModel.DataAnnotations;

namespace AgriConnect.FarmerService.Entities;

public class SupplyRequest
{
    public Guid Id { get; set; } = Guid.NewGuid();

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

    [Required]
    [StringLength(30)]
    public string Status { get; set; } = "Pending";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}