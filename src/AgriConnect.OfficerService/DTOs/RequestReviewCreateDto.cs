
using System.ComponentModel.DataAnnotations;

namespace AgriConnect.OfficerService.DTOs;

public class RequestReviewCreateDto
{
    public Guid SupplyRequestId { get; set; }

    public Guid OfficerId { get; set; }

    [Required]
    [StringLength(30)]
    public string ComplianceStatus { get; set; } = "Pending";

    [Required]
    [StringLength(30)]
    public string Decision { get; set; } = "Pending";

    [StringLength(1000)]
    public string ReviewNotes { get; set; } = string.Empty;
}
