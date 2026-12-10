using System.ComponentModel.DataAnnotations;

namespace AgriConnect.Client.Models
{
    public class FarmerOrderPageViewModel
    {
        [Required]
        public string FarmerId { get; set; } = string.Empty;

        [Required]
        public string SupplyRequestId { get; set; } = string.Empty;

        [Required]
        public string SelectedQuotationId { get; set; } = string.Empty;

        [Range(0.01, 1000000)]
        public decimal Quantity { get; set; }

        [Required]
        public string Unit { get; set; } = "kg";

        [Required]
        public string DeliveryLocation { get; set; } = string.Empty;

        public List<FarmerOrderItemViewModel> Orders { get; set; }
            = new List<FarmerOrderItemViewModel>();
    }

    public class FarmerOrderItemViewModel
    {
        public Guid Id { get; set; }

        public Guid FarmerId { get; set; }

        public Guid SupplyRequestId { get; set; }

        public Guid SelectedQuotationId { get; set; }

        public Guid SupplierId { get; set; }

        public decimal Quantity { get; set; }

        public string Unit { get; set; } = string.Empty;

        public decimal UnitPrice { get; set; }

        public decimal TotalAmount { get; set; }

        public string DeliveryLocation { get; set; } = string.Empty;

        public string Status { get; set; } = string.Empty;

        public DateTime CreatedAtUtc { get; set; }
    }
}