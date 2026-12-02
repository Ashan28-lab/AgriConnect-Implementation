using System.ComponentModel.DataAnnotations;

namespace AgriConnect.SupplierService.DTOs;

public class DeliveryStatusUpdateDto
{
    [Required]
    [StringLength(30)]
    public string Status { get; set; } = string.Empty;

    [StringLength(100)]
    public string TrackingNumber { get; set; } = string.Empty;
}