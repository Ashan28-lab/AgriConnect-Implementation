using System.ComponentModel.DataAnnotations;

namespace AgriConnect.Client.Models;

public class SupplierIncomingRequestViewModel
{
    public Guid Id { get; set; }
    public Guid SupplyRequestId { get; set; }
    public Guid FarmerId { get; set; }
    public Guid SupplierId { get; set; }
    public string FarmerName { get; set; } = string.Empty;
    public string FarmerRegion { get; set; } = string.Empty;
    public string ItemName { get; set; } = string.Empty;
    public decimal Quantity { get; set; }
    public string Unit { get; set; } = string.Empty;
    public string DeliveryLocation { get; set; } = string.Empty;
    public DateTime PreferredDeliveryDate { get; set; }
    public string Status { get; set; } = string.Empty;
    public DateTime ReceivedAtUtc { get; set; }
}

public class SupplierQuotationPageViewModel
{
    [Required]
    public string SupplierId { get; set; } = string.Empty;

    [Required]
    public string SupplyRequestId { get; set; } = string.Empty;

    [Range(0.01, 1000000)]
    public decimal UnitPrice { get; set; }

    [Range(0.01, 1000000)]
    public decimal AvailableQuantity { get; set; }

    [Required]
    [StringLength(30)]
    public string Unit { get; set; } = string.Empty;

    public DateTime EstimatedDeliveryDate { get; set; }
        = DateTime.Today.AddDays(7);

    public DateTime ValidUntilUtc { get; set; }
        = DateTime.Today.AddDays(14);

    [StringLength(1000)]
    public string Notes { get; set; } = string.Empty;

    public List<SupplierQuotationItemViewModel> Quotations { get; set; }
        = new();
}

public class SupplierQuotationItemViewModel
{
    public Guid Id { get; set; }
    public Guid SupplierId { get; set; }
    public Guid SupplyRequestId { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal AvailableQuantity { get; set; }
    public string Unit { get; set; } = string.Empty;
    public DateTime EstimatedDeliveryDate { get; set; }
    public DateTime ValidUntilUtc { get; set; }
    public string Status { get; set; } = string.Empty;
    public string Notes { get; set; } = string.Empty;
    public Guid? ReviewedByOfficerId { get; set; }
    public string ReviewNotes { get; set; } = string.Empty;
    public DateTime? ReviewedAtUtc { get; set; }
    public DateTime CreatedAtUtc { get; set; }
}

public class SupplierDeliveryPageViewModel
{
    [Required]
    public string SupplierId { get; set; } = string.Empty;

    [Required]
    public string QuotationId { get; set; } = string.Empty;

    [Required]
    public string SupplyRequestId { get; set; } = string.Empty;

    [Required]
    [StringLength(250)]
    public string DeliveryAddress { get; set; } = string.Empty;

    public List<SupplierDeliveryItemViewModel> Deliveries { get; set; }
        = new();
}

public class SupplierDeliveryItemViewModel
{
    public Guid Id { get; set; }
    public Guid SupplierId { get; set; }
    public Guid QuotationId { get; set; }
    public Guid SupplyRequestId { get; set; }
    public string DeliveryAddress { get; set; } = string.Empty;
    public string TrackingNumber { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public DateTime? DispatchedAtUtc { get; set; }
    public DateTime? DeliveredAtUtc { get; set; }
    public DateTime CreatedAtUtc { get; set; }
}