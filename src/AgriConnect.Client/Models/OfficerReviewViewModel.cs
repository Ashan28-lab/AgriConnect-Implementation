
using System.ComponentModel.DataAnnotations;

namespace AgriConnect.Client.Models
{
    public class OfficerReviewViewModel
    {
        [Required]
        public string SupplyRequestId { get; set; } = string.Empty;

        [Required]
        public string OfficerId { get; set; } = string.Empty;

        [Required]
        [StringLength(30)]
        public string ComplianceStatus { get; set; } = "Pending";

        [Required]
        [StringLength(30)]
        public string Decision { get; set; } = "Pending";

        [StringLength(1000)]
        public string ReviewNotes { get; set; } = string.Empty;
    }
}
