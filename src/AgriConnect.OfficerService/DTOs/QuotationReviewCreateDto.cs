
using System.ComponentModel.DataAnnotations;

namespace AgriConnect.OfficerService.DTOs;

public class QuotationReviewCreateDto
{
    [Required]
    public Guid QuotationId { get; set; }

    [Required]
    public Guid SupplyRequestId { get; set; }

    [Required]
    public Guid OfficerId { get; set; }

    [Required]
    [RegularExpression("^(Approved|Rejected)$",
        ErrorMessage = "Decision must be Approved or Rejected.")]
    public string Decision { get; set; } = string.Empty;

    [StringLength(1000)]
    public string ReviewNotes { get; set; } = string.Empty;

    [Required]
    [StringLength(30)]
    public string Status { get; set; } = string.Empty;
}
