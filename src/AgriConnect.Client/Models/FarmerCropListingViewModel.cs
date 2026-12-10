
using System.ComponentModel.DataAnnotations;

namespace AgriConnect.Client.Models
{
    public class FarmerCropListingViewModel
    {
        [Required]
        public string FarmerId { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string CropName { get; set; } = string.Empty;

        [StringLength(500)]
        public string Description { get; set; } = string.Empty;

        [Range(0.01, 1000000)]
        public decimal QuantityAvailable { get; set; }

        [Required]
        [StringLength(30)]
        public string Unit { get; set; } = string.Empty;

        [Range(0, 1000000)]
        public decimal PricePerUnit { get; set; }

        [Required]
        [StringLength(250)]
        public string Location { get; set; } = string.Empty;

        public DateTime HarvestDate { get; set; }

        public List<FarmerCropListingItemViewModel> Listings
            { get; set; } = new List<FarmerCropListingItemViewModel>();
    }

    public class FarmerCropListingItemViewModel
    {
        public Guid Id { get; set; }

        public Guid FarmerId { get; set; }

        public string CropName { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public decimal QuantityAvailable { get; set; }

        public string Unit { get; set; } = string.Empty;

        public decimal PricePerUnit { get; set; }

        public string Location { get; set; } = string.Empty;

        public DateTime HarvestDate { get; set; }

        public string Status { get; set; } = string.Empty;

        public DateTime CreatedAtUtc { get; set; }
    }
}
