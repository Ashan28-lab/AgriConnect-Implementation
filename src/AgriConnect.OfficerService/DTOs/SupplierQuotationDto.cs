
namespace AgriConnect.OfficerService.DTOs;

public class SupplierQuotationDto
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
