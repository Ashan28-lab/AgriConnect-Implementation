
using System.ComponentModel.DataAnnotations;

namespace AgriConnect.Client.Models
{
    public class SupplyRequestPageViewModel
    {
        [Required]
        public string FarmerId { get; set; } = string.Empty;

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

        public DateTime PreferredDeliveryDate { get; set; } = DateTime.Today;

        public List<SupplyRequestItemViewModel> Requests { get; set; } = new();
    }

    public class SupplyRequestItemViewModel
    {
        public Guid Id { get; set; }

        public Guid FarmerId { get; set; }

        public string ItemName { get; set; } = string.Empty;

        public decimal Quantity { get; set; }

        public string Unit { get; set; } = string.Empty;

        public string DeliveryLocation { get; set; } = string.Empty;

        public DateTime PreferredDeliveryDate { get; set; }

        public string Status { get; set; } = string.Empty;
    }
}
