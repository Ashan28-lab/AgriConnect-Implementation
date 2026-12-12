using System.ComponentModel.DataAnnotations;

namespace AgriConnect.Client.Models
{
    public class SupplierInventoryPageViewModel
    {
        [Required]
        public string SupplierId { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string ItemName { get; set; } = string.Empty;

        [StringLength(500)]
        public string Description { get; set; } = string.Empty;

        [Range(0, 1000000)]
        public decimal QuantityAvailable { get; set; }

        [Required]
        [StringLength(30)]
        public string Unit { get; set; } = string.Empty;

        [Range(0, 1000000)]
        public decimal UnitPrice { get; set; }

        public List<SupplierInventoryItemViewModel> Items { get; set; }
            = new List<SupplierInventoryItemViewModel>();
    }

    public class SupplierInventoryItemViewModel
    {
        public Guid Id { get; set; }

        public Guid SupplierId { get; set; }

        public string ItemName { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public decimal QuantityAvailable { get; set; }

        public string Unit { get; set; } = string.Empty;

        public decimal UnitPrice { get; set; }

        public DateTime UpdatedAtUtc { get; set; }
    }
}