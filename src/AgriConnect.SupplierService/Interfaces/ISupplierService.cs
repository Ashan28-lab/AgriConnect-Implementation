using AgriConnect.SupplierService.DTOs;
using AgriConnect.SupplierService.Entities;

namespace AgriConnect.SupplierService.Interfaces;

public interface ISupplierService
{
    Task<Supplier> CreateSupplierAsync(SupplierCreateDto dto);
    Task<Supplier?> GetSupplierByEmailAsync(string email);

    Task<Supplier?> UpdateSupplierStatusAsync(
    Guid supplierId,
    bool isActive);
    Task<IReadOnlyList<Supplier>> GetAllSuppliersAsync();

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

    Task<IReadOnlyList<Delivery>> GetDeliveriesBySupplierAsync(
        Guid supplierId);

    Task<IReadOnlyList<IncomingSupplyRequest>>
        ReceiveIncomingRequestAsync(
            IncomingSupplyRequestCreateDto dto);

    Task<IReadOnlyList<IncomingSupplyRequest>>
        GetIncomingRequestsAsync(Guid supplierId);

    Task<Quotation> UpdateQuotationStatusAsync(
        Guid quotationId,
        QuotationStatusUpdateDto dto);

    Task<IReadOnlyList<Quotation>> GetApprovedQuotationsAsync(
        Guid supplyRequestId);

    Task<IReadOnlyList<Quotation>> GetSubmittedQuotationsAsync();

    // Admin: Get all incoming supply requests
    Task<IReadOnlyList<IncomingSupplyRequest>>
        GetAllIncomingRequestsAsync();

    // Admin: Get all deliveries
    Task<IReadOnlyList<Delivery>>
        GetAllDeliveriesAsync();
}