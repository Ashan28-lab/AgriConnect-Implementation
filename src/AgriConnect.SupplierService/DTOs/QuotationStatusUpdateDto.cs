using System.ComponentModel.DataAnnotations;

namespace AgriConnect.SupplierService.DTOs;

public class QuotationStatusUpdateDto
{
    [Required]
    public Guid OfficerId { get; set; }

    [Required]
    [StringLength(30)]
    public string Status { get; set; } = string.Empty;

    [StringLength(500)]
    public string ReviewNotes { get; set; } = string.Empty;
}