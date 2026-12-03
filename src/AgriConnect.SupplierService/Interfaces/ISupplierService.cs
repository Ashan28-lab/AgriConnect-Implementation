using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using AgriConnect.SupplierService.DTOs;
using AgriConnect.SupplierService.Entities;

namespace AgriConnect.SupplierService.Interfaces;

public interface ISupplierService
{
    Task<Supplier> CreateSupplierAsync(SupplierCreateDto dto);

    Task<InventoryItem> AddInventoryItemAsync(
        InventoryItemCreateDto dto);

    Task<IReadOnlyList<InventoryItem>> GetInventoryAsync(
        Guid supplierId);

    Task<Quotation> CreateQuotationAsync(
        QuotationCreateDto dto);

    Task<Delivery> CreateDeliveryAsync(
        DeliveryCreateDto dto);

    Task<Delivery> UpdateDeliveryStatusAsync(
        Guid deliveryId,
        DeliveryStatusUpdateDto dto);

    Task<IReadOnlyList<Quotation>> GetQuotationsBySupplierAsync(
        Guid supplierId);
}