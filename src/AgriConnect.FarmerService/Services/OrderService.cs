
using AgriConnect.FarmerService.Data;
using AgriConnect.FarmerService.DTOs;
using AgriConnect.FarmerService.Entities;
using AgriConnect.FarmerService.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace AgriConnect.FarmerService.Services
{
    public class OrderService : IOrderService
    {
        private readonly FarmerDbContext _context;
        private readonly SupplierQuotationApiClient _quotationApiClient;

        public OrderService(
            FarmerDbContext context,
            SupplierQuotationApiClient quotationApiClient)
        {
            _context = context;
            _quotationApiClient = quotationApiClient;
        }

        public async Task<Order> CreateOrderAsync(OrderCreateDto dto)
        {
            var farmer = await _context.Farmers
                .FirstOrDefaultAsync(f => f.Id == dto.FarmerId);

            if (farmer == null)
                throw new InvalidOperationException("Farmer not found.");

            var request = await _context.SupplyRequests
                .FirstOrDefaultAsync(r =>
                    r.Id == dto.SupplyRequestId &&
                    r.FarmerId == dto.FarmerId);

            if (request == null)
                throw new InvalidOperationException(
                    "Supply request not found for this farmer.");

            if (dto.Quantity <= 0)
                throw new InvalidOperationException(
                    "Order quantity must be greater than zero.");

            if (dto.SelectedQuotationId == Guid.Empty)
                throw new InvalidOperationException(
                    "Please select a quotation.");

            if (string.IsNullOrWhiteSpace(dto.Unit) ||
                string.IsNullOrWhiteSpace(dto.DeliveryLocation))
                throw new InvalidOperationException(
                    "Unit and delivery location are required.");

            var quotations =
                await _quotationApiClient.GetApprovedQuotationsAsync(
                    dto.SupplyRequestId);

            var selectedQuotation = quotations.FirstOrDefault(q =>
                q.Id == dto.SelectedQuotationId &&
                q.SupplyRequestId == dto.SupplyRequestId &&
                string.Equals(
                    q.Status,
                    "Approved",
                    StringComparison.OrdinalIgnoreCase));

            if (selectedQuotation == null)
                throw new InvalidOperationException(
                    "Selected quotation is not approved or does not exist.");

            if (dto.Quantity > selectedQuotation.AvailableQuantity)
                throw new InvalidOperationException(
                    "Requested quantity exceeds available quantity.");

            if (!string.Equals(
                dto.Unit.Trim(),
                selectedQuotation.Unit.Trim(),
                StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException(
                    "Order unit does not match quotation unit.");

            if (selectedQuotation.UnitPrice <= 0)
                throw new InvalidOperationException(
                    "Invalid quotation price.");

            var order = new Order
            {
                Id = Guid.NewGuid(),
                FarmerId = dto.FarmerId,
                SupplyRequestId = dto.SupplyRequestId,
                SelectedQuotationId = selectedQuotation.Id,
                SupplierId = selectedQuotation.SupplierId,
                Quantity = dto.Quantity,
                Unit = selectedQuotation.Unit,
                UnitPrice = selectedQuotation.UnitPrice,
                TotalAmount = dto.Quantity * selectedQuotation.UnitPrice,
                DeliveryLocation = dto.DeliveryLocation.Trim(),
                Status = "Confirmed",
                CreatedAtUtc = DateTime.UtcNow
            };

            _context.Orders.Add(order);
            await _context.SaveChangesAsync();

            return order;
        }

        public async Task<Order?> GetOrderByIdAsync(Guid id)
        {
            return await _context.Orders
                .FirstOrDefaultAsync(o => o.Id == id);
        }

        public async Task<List<Order>> GetOrdersByFarmerAsync(
            Guid farmerId)
        {
            return await _context.Orders
                .Where(o => o.FarmerId == farmerId)
                .OrderByDescending(o => o.CreatedAtUtc)
                .ToListAsync();
        }

        public async Task<List<ApprovedQuotationDto>>
            GetApprovedQuotationsAsync(Guid supplyRequestId)
        {
            var requestExists = await _context.SupplyRequests
                .AnyAsync(r => r.Id == supplyRequestId);

            if (!requestExists)
                throw new InvalidOperationException(
                    "Supply request not found.");

            return await _quotationApiClient
                .GetApprovedQuotationsAsync(supplyRequestId);
        }
    }
}
