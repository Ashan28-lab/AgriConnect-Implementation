
using System.ComponentModel.DataAnnotations;

namespace AgriConnect.FarmerService.DTOs
{
    public class SupplyRequestStatusUpdateDto
    {
        [Required]
        [StringLength(30)]
        public string Status { get; set; } = string.Empty;
    }
}
