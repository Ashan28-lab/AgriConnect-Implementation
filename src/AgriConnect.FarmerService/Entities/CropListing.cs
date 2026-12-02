
using System.ComponentModel.DataAnnotations;

namespace AgriConnect.FarmerService.Entities;

public class CropListing
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid FarmerId { get; set; }

    [Required]
    [StringLength(100)]
    public string CropName { get; set; } = string.Empty;

    [StringLength(500)]
    public string Description { get; set; } = string.Empty;

    [Range(0.01, 1000000)]
    public decimal QuantityAvailable { get; set; }

    [Required]
    [StringLength(30)]
    public string Unit { get; set; } = string.Empty;

    [Range(0, 1000000)]
    public decimal PricePerUnit { get; set; }

    [Required]
    [StringLength(250)]
    public string Location { get; set; } = string.Empty;

    public DateTime HarvestDate { get; set; }

    [Required]
    [StringLength(30)]
    public string Status { get; set; } = "Available";

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}
