
using System.ComponentModel.DataAnnotations;

namespace AgriConnect.OfficerService.Entities;

public class RequestReview
{
    public Guid Id { get; set; } = Guid.NewGuid();

    // Reference to the Farmer Service request.
    public Guid SupplyRequestId { get; set; }

    // Reference to the Supplier Service quotation.
    public Guid? QuotationId { get; set; }

    public Guid OfficerId { get; set; }

    [Required]
    [StringLength(30)]
    public string ComplianceStatus { get; set; } = "Pending";

    [Required]
    [StringLength(30)]
    public string Decision { get; set; } = "Pending";

    [StringLength(1000)]
    public string ReviewNotes { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

    public DateTime? ReviewedAtUtc { get; set; }
}
