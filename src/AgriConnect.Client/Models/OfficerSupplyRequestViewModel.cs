
namespace AgriConnect.Client.Models
{
    public class OfficerSupplyRequestViewModel
    {
        public Guid Id { get; set; }

        public Guid FarmerId { get; set; }

        public string ItemName { get; set; } = string.Empty;

        public decimal Quantity { get; set; }

        public string Unit { get; set; } = string.Empty;

        public string DeliveryLocation { get; set; } = string.Empty;

        public DateTime PreferredDeliveryDate { get; set; }

        public string Status { get; set; } = string.Empty;

        public DateTime CreatedAtUtc { get; set; }
    }
}
