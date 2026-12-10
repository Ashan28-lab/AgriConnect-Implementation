
using System.ComponentModel.DataAnnotations;

namespace AgriConnect.Client.Models
{
    public class OfficerRecommendationViewModel
    {
        [Required]
        public string OfficerId { get; set; } = string.Empty;

        [Required]
        public string FarmerId { get; set; } = string.Empty;

        [Required]
        [StringLength(150)]
        public string Title { get; set; } = string.Empty;

        [Required]
        [StringLength(2000)]
        public string Message { get; set; } = string.Empty;

        [StringLength(100)]
        public string Category { get; set; } = string.Empty;
    }
}
