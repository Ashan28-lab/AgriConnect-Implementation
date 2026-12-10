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

    // 1. Register a new supplier
    public async Task<Supplier> CreateSupplierAsync(
        SupplierCreateDto dto)
    {
        bool emailExists = await _context.Suppliers
            .AnyAsync(s => s.Email == dto.Email);

        if (emailExists)
        {
            throw new InvalidOperationException(
                "A supplier with this email already exists.");
        }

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

    // 2. Add a new inventory item
    public async Task<InventoryItem> AddInventoryItemAsync(
        InventoryItemCreateDto dto)
    {
        var supplier = await _context.Suppliers
            .FindAsync(dto.SupplierId);

        if (supplier == null)
        {
            throw new KeyNotFoundException(
                "Supplier not found.");
        }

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

    // 3. Get inventory items by supplier
    public async Task<IReadOnlyList<InventoryItem>> GetInventoryAsync(
        Guid supplierId)
    {
        return await _context.InventoryItems
            .Where(i => i.SupplierId == supplierId)
            .OrderBy(i => i.ItemName)
            .ToListAsync();
    }

    // 4. Create a quotation
    public async Task<Quotation> CreateQuotationAsync(
        QuotationCreateDto dto)
    {
        var supplier = await _context.Suppliers
            .FindAsync(dto.SupplierId);

        if (supplier == null)
        {
            throw new KeyNotFoundException(
                "Supplier not found.");
        }

        if (dto.SupplyRequestId == Guid.Empty)
        {
            throw new ArgumentException(
                "A valid supply request ID is required.");
        }

        if (dto.ValidUntilUtc <= DateTime.UtcNow)
        {
            throw new ArgumentException(
                "Quotation validity date must be in the future.");
        }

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

    // 5. Create a delivery
    public async Task<Delivery> CreateDeliveryAsync(
        DeliveryCreateDto dto)
    {
        var quotation = await _context.Quotations
            .FirstOrDefaultAsync(q =>
                q.Id == dto.QuotationId &&
                q.SupplierId == dto.SupplierId &&
                q.SupplyRequestId == dto.SupplyRequestId);

        if (quotation == null)
        {
            throw new KeyNotFoundException(
                "Matching quotation not found.");
        }

        var delivery = new Delivery
        {
            SupplierId = dto.SupplierId,
            QuotationId = dto.QuotationId,
            SupplyRequestId = dto.SupplyRequestId,
            DeliveryAddress = dto.DeliveryAddress,
            TrackingNumber = $"AGR-{Guid.NewGuid().ToString("N")[..12].ToUpperInvariant()}",
            Status = "Pending",
            CreatedAtUtc = DateTime.UtcNow
        };

        _context.Deliveries.Add(delivery);
        await _context.SaveChangesAsync();

        return delivery;
    }

    // 6. Update delivery status
    public async Task<Delivery> UpdateDeliveryStatusAsync(
        Guid deliveryId,
        DeliveryStatusUpdateDto dto)
    {
        var delivery = await _context.Deliveries
            .FirstOrDefaultAsync(d => d.Id == deliveryId);

        if (delivery == null)
        {
            throw new KeyNotFoundException(
                "Delivery not found.");
        }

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
            newStatus,
            StringComparer.OrdinalIgnoreCase))
        {
            throw new ArgumentException(
                "Invalid delivery status.");
        }

        delivery.Status = newStatus;

        if (!string.IsNullOrWhiteSpace(dto.TrackingNumber))
        {
            delivery.TrackingNumber = dto.TrackingNumber;
        }

        if (newStatus.Equals(
            "Dispatched",
            StringComparison.OrdinalIgnoreCase))
        {
            delivery.DispatchedAtUtc = DateTime.UtcNow;
        }

        if (newStatus.Equals(
            "Delivered",
            StringComparison.OrdinalIgnoreCase))
        {
            delivery.DeliveredAtUtc = DateTime.UtcNow;
        }

        await _context.SaveChangesAsync();

        return delivery;
    }

    // 7. Get quotations by supplier
    public async Task<IReadOnlyList<Quotation>>
        GetQuotationsBySupplierAsync(Guid supplierId)
    {
        return await _context.Quotations
            .Where(q => q.SupplierId == supplierId)
            .OrderByDescending(q => q.CreatedAtUtc)
            .ToListAsync();
    }
}