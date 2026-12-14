using Microsoft.EntityFrameworkCore;
using AgriConnect.SupplierService.Data;
using AgriConnect.SupplierService.DTOs;
using AgriConnect.SupplierService.Entities;
using AgriConnect.SupplierService.Interfaces;

namespace AgriConnect.SupplierService.Services;

public class SupplierService : ISupplierService
{
    private readonly SupplierDbContext _context;

    public SupplierService(SupplierDbContext context)
    {
        _context = context;
    }

    // Create Supplier
    public async Task<Supplier> CreateSupplierAsync(
        SupplierCreateDto dto)
    {
        bool emailExists = await _context.Suppliers
            .AnyAsync(s => s.Email == dto.Email);

        if (emailExists)
            throw new InvalidOperationException(
                "A supplier with this email already exists.");

        var supplier = new Supplier
        {
            BusinessName = dto.BusinessName,
            ContactPerson = dto.ContactPerson,
            Email = dto.Email,
            PhoneNumber = dto.PhoneNumber,
            Address = dto.Address,
            Region = dto.Region
        };

        _context.Suppliers.Add(supplier);
        await _context.SaveChangesAsync();

        return supplier;
    }
    // Get Supplier by Email
   public async Task<Supplier?> GetSupplierByEmailAsync(string email)
  {
    if (string.IsNullOrWhiteSpace(email))
        return null;

    var normalizedEmail = email.Trim().ToLower();

    return await _context.Suppliers
        .FirstOrDefaultAsync(s =>
            s.Email.ToLower() == normalizedEmail);
  }

  // Update Supplier account status
public async Task<Supplier?> UpdateSupplierStatusAsync(
    Guid supplierId,
    bool isActive)
{
    var supplier = await _context.Suppliers
        .FirstOrDefaultAsync(s => s.Id == supplierId);

    if (supplier == null)
        return null;

    supplier.IsActive = isActive;

    await _context.SaveChangesAsync();

    return supplier;
}

  // Get all suppliers for Admin Service
public async Task<IReadOnlyList<Supplier>> GetAllSuppliersAsync()
{
    return await _context.Suppliers
        .AsNoTracking()
        .OrderBy(s => s.BusinessName)
        .ToListAsync();
}

    // Add Inventory
    public async Task<InventoryItem> AddInventoryItemAsync(
        InventoryItemCreateDto dto)
    {
        var supplier = await _context.Suppliers
            .FindAsync(dto.SupplierId);

        if (supplier == null)
            throw new KeyNotFoundException("Supplier not found.");

        var item = new InventoryItem
        {
            SupplierId = dto.SupplierId,
            ItemName = dto.ItemName,
            Description = dto.Description,
            QuantityAvailable = dto.QuantityAvailable,
            Unit = dto.Unit,
            UnitPrice = dto.UnitPrice,
            LastUpdatedAtUtc = DateTime.UtcNow
        };

        _context.InventoryItems.Add(item);
        await _context.SaveChangesAsync();

        return item;
    }

    // Get Supplier Inventory
    public async Task<IReadOnlyList<InventoryItem>>
        GetInventoryAsync(Guid supplierId)
    {
        return await _context.InventoryItems
            .Where(i => i.SupplierId == supplierId)
            .OrderBy(i => i.ItemName)
            .ToListAsync();
    }

    // Create Quotation
    public async Task<Quotation> CreateQuotationAsync(
        QuotationCreateDto dto)
    {
        var supplier = await _context.Suppliers
            .FindAsync(dto.SupplierId);

        if (supplier == null)
            throw new KeyNotFoundException("Supplier not found.");

        if (dto.SupplyRequestId == Guid.Empty)
            throw new ArgumentException(
                "A valid supply request ID is required.");

        if (dto.ValidUntilUtc <= DateTime.UtcNow)
            throw new ArgumentException(
                "Quotation validity date must be in the future.");

        var quotation = new Quotation
        {
            SupplierId = dto.SupplierId,
            SupplyRequestId = dto.SupplyRequestId,
            UnitPrice = dto.UnitPrice,
            AvailableQuantity = dto.AvailableQuantity,
            Unit = dto.Unit,
            EstimatedDeliveryDate = dto.EstimatedDeliveryDate,
            ValidUntilUtc = dto.ValidUntilUtc,
            Notes = dto.Notes,
            Status = "Submitted",
            CreatedAtUtc = DateTime.UtcNow
        };

        _context.Quotations.Add(quotation);
        await _context.SaveChangesAsync();

        return quotation;
    }

    // Officer approves or rejects a quotation
    public async Task<Quotation> UpdateQuotationStatusAsync(
        Guid quotationId,
        QuotationStatusUpdateDto dto)
    {
        if (dto.OfficerId == Guid.Empty)
            throw new ArgumentException(
                "Valid Officer ID is required.");

        var quotation = await _context.Quotations
            .FirstOrDefaultAsync(q => q.Id == quotationId);

        if (quotation == null)
            throw new KeyNotFoundException("Quotation not found.");

        var newStatus = dto.Status?.Trim();

        if (!string.Equals(
                newStatus, "Approved",
                StringComparison.OrdinalIgnoreCase) &&
            !string.Equals(
                newStatus, "Rejected",
                StringComparison.OrdinalIgnoreCase))
        {
            throw new ArgumentException(
                "Quotation status must be Approved or Rejected.");
        }

        if (!string.Equals(
                quotation.Status, "Submitted",
                StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException(
                "Only submitted quotations can be reviewed.");
        }

        quotation.Status =
            string.Equals(
                newStatus, "Approved",
                StringComparison.OrdinalIgnoreCase)
                ? "Approved"
                : "Rejected";

        quotation.ReviewedByOfficerId = dto.OfficerId;
        quotation.ReviewNotes = dto.ReviewNotes?.Trim() ?? string.Empty;
        quotation.ReviewedAtUtc = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return quotation;
    }

    // Farmer retrieves approved quotations for a supply request
    public async Task<IReadOnlyList<Quotation>>
        GetApprovedQuotationsAsync(Guid supplyRequestId)
    {
        if (supplyRequestId == Guid.Empty)
            throw new ArgumentException(
                "Valid supply request ID is required.");

        return await _context.Quotations
            .Where(q =>
                q.SupplyRequestId == supplyRequestId &&
                q.Status == "Approved" &&
                q.ValidUntilUtc > DateTime.UtcNow)
            .OrderBy(q => q.UnitPrice)
            .ToListAsync();
    }

    // Create Delivery
    public async Task<Delivery> CreateDeliveryAsync(
        DeliveryCreateDto dto)
    {
        var quotation = await _context.Quotations
            .FirstOrDefaultAsync(q =>
                q.Id == dto.QuotationId &&
                q.SupplierId == dto.SupplierId &&
                q.SupplyRequestId == dto.SupplyRequestId);

        if (quotation == null)
            throw new KeyNotFoundException(
                "Matching quotation not found.");

        var delivery = new Delivery
        {
            SupplierId = dto.SupplierId,
            QuotationId = dto.QuotationId,
            SupplyRequestId = dto.SupplyRequestId,
            DeliveryAddress = dto.DeliveryAddress,
            TrackingNumber =
                $"AGR-{Guid.NewGuid().ToString("N")[..12].ToUpperInvariant()}",
            Status = "Pending",
            CreatedAtUtc = DateTime.UtcNow
        };

        _context.Deliveries.Add(delivery);
        await _context.SaveChangesAsync();

        return delivery;
    }

    // Update Delivery Status
    public async Task<Delivery> UpdateDeliveryStatusAsync(
        Guid deliveryId,
        DeliveryStatusUpdateDto dto)
    {
        var delivery = await _context.Deliveries
            .FirstOrDefaultAsync(d => d.Id == deliveryId);

        if (delivery == null)
            throw new KeyNotFoundException("Delivery not found.");

        var allowedStatuses = new[]
        {
            "Pending",
            "Dispatched",
            "InTransit",
            "Delivered",
            "Cancelled"
        };

        var newStatus = dto.Status.Trim();

        if (!allowedStatuses.Contains(
            newStatus, StringComparer.OrdinalIgnoreCase))
        {
            throw new ArgumentException(
                "Invalid delivery status.");
        }

        delivery.Status = newStatus;

        if (!string.IsNullOrWhiteSpace(dto.TrackingNumber))
            delivery.TrackingNumber = dto.TrackingNumber;

        if (newStatus.Equals(
            "Dispatched", StringComparison.OrdinalIgnoreCase))
            delivery.DispatchedAtUtc = DateTime.UtcNow;

        if (newStatus.Equals(
            "Delivered", StringComparison.OrdinalIgnoreCase))
            delivery.DeliveredAtUtc = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return delivery;
    }

    // Get Quotations by Supplier
    public async Task<IReadOnlyList<Quotation>>
        GetQuotationsBySupplierAsync(Guid supplierId)
    {
        return await _context.Quotations
            .Where(q => q.SupplierId == supplierId)
            .OrderByDescending(q => q.CreatedAtUtc)
            .ToListAsync();
    }

    // Get Deliveries by Supplier
    public async Task<IReadOnlyList<Delivery>>
        GetDeliveriesBySupplierAsync(Guid supplierId)
    {
        return await _context.Deliveries
            .Where(d => d.SupplierId == supplierId)
            .OrderByDescending(d => d.CreatedAtUtc)
            .ToListAsync();
    }

    // Receive Farmer Supply Request and distribute by region
    public async Task<IReadOnlyList<IncomingSupplyRequest>>
        ReceiveIncomingRequestAsync(
            IncomingSupplyRequestCreateDto dto)
    {
        if (dto.SupplyRequestId == Guid.Empty ||
            dto.FarmerId == Guid.Empty)
        {
            throw new ArgumentException(
                "Invalid request or farmer ID.");
        }

        var region = dto.FarmerRegion.Trim();

        var matchingSuppliers = await _context.Suppliers
            .Where(s => s.Region != null &&
                s.Region.Trim().ToLower() == region.ToLower())
            .ToListAsync();

        if (matchingSuppliers.Count == 0)
            return Array.Empty<IncomingSupplyRequest>();

        var supplierIds = matchingSuppliers
            .Select(s => s.Id)
            .ToList();

        var existing = await _context.IncomingSupplyRequests
            .Where(r =>
                r.SupplyRequestId == dto.SupplyRequestId &&
                supplierIds.Contains(r.SupplierId))
            .Select(r => r.SupplierId)
            .ToListAsync();

        var newRequests = matchingSuppliers
            .Where(s => !existing.Contains(s.Id))
            .Select(s => new IncomingSupplyRequest
            {
                Id = Guid.NewGuid(),
                SupplyRequestId = dto.SupplyRequestId,
                FarmerId = dto.FarmerId,
                SupplierId = s.Id,
                FarmerName = dto.FarmerName.Trim(),
                FarmerRegion = region,
                ItemName = dto.ItemName.Trim(),
                Quantity = dto.Quantity,
                Unit = dto.Unit.Trim(),
                DeliveryLocation = dto.DeliveryLocation.Trim(),
                PreferredDeliveryDate = dto.PreferredDeliveryDate,
                Status = "Received",
                ReceivedAtUtc = DateTime.UtcNow
            })
            .ToList();

        if (newRequests.Count > 0)
        {
            _context.IncomingSupplyRequests.AddRange(newRequests);
            await _context.SaveChangesAsync();
        }

        return await _context.IncomingSupplyRequests
            .Where(r =>
                r.SupplyRequestId == dto.SupplyRequestId &&
                supplierIds.Contains(r.SupplierId))
            .ToListAsync();
    }

    // Get incoming requests for one Supplier
    public async Task<IReadOnlyList<IncomingSupplyRequest>>
        GetIncomingRequestsAsync(Guid supplierId)
    {
        var supplierExists = await _context.Suppliers
            .AnyAsync(s => s.Id == supplierId);

        if (!supplierExists)
            throw new KeyNotFoundException("Supplier not found.");

        return await _context.IncomingSupplyRequests
            .Where(r => r.SupplierId == supplierId)
            .OrderByDescending(r => r.ReceivedAtUtc)
            .ToListAsync();
    }

    // Get all quotations waiting for Officer review
    public async Task<IReadOnlyList<Quotation>>
        GetSubmittedQuotationsAsync()
    {
        return await _context.Quotations
            .AsNoTracking()
            .Where(q => q.Status == "Submitted")
            .OrderBy(q => q.CreatedAtUtc)
            .ToListAsync();
    }

    // ==================================================
    // ADMIN: GET ALL INCOMING SUPPLY REQUESTS
    // ==================================================

    public async Task<IReadOnlyList<IncomingSupplyRequest>>
        GetAllIncomingRequestsAsync()
    {
        return await _context.IncomingSupplyRequests
            .AsNoTracking()
            .OrderByDescending(r => r.ReceivedAtUtc)
            .ToListAsync();
    }

    // ==================================================
    // ADMIN: GET ALL DELIVERIES
    // ==================================================

    public async Task<IReadOnlyList<Delivery>>
        GetAllDeliveriesAsync()
    {
        return await _context.Deliveries
            .AsNoTracking()
            .OrderByDescending(d => d.CreatedAtUtc)
            .ToListAsync();
    }
}