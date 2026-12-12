using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace AgriConnect.SupplierService.Entities;

public class Quotation
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid SupplierId { get; set; }

    public Guid SupplyRequestId { get; set; }

    [Range(0.01, 1000000)]
    [Precision(18, 2)]
    public decimal UnitPrice { get; set; }

    [Range(0.01, 1000000)]
    [Precision(18, 3)]
    public decimal AvailableQuantity { get; set; }

    [Required]
    [StringLength(30)]
    public string Unit { get; set; } = string.Empty;

    public DateTime EstimatedDeliveryDate { get; set; }

    public DateTime ValidUntilUtc { get; set; }

    [Required]
    [StringLength(30)]
    public string Status { get; set; } = "Submitted";

    [StringLength(500)]
    public string Notes { get; set; } = string.Empty;

    // Officer review information
    public Guid? ReviewedByOfficerId { get; set; }

    [StringLength(500)]
    public string ReviewNotes { get; set; } = string.Empty;

    public DateTime? ReviewedAtUtc { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}