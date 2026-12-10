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

        public OrderService(FarmerDbContext context)
        {
            _context = context;
        }

        public async Task<Order> CreateOrderAsync(OrderCreateDto dto)
        {
            var farmerExists = await _context.Farmers
                .AnyAsync(f => f.Id == dto.FarmerId);

            if (!farmerExists)
                throw new InvalidOperationException("Farmer not found.");

            var requestExists = await _context.SupplyRequests
                .AnyAsync(r => r.Id == dto.SupplyRequestId
                            && r.FarmerId == dto.FarmerId);

            if (!requestExists)
                throw new InvalidOperationException(
                    "Supply request not found for this farmer.");

            if (dto.Quantity <= 0)
                throw new InvalidOperationException(
                    "Order quantity must be greater than zero.");

            var order = new Order
            {
                Id = Guid.NewGuid(),
                FarmerId = dto.FarmerId,
                SupplyRequestId = dto.SupplyRequestId,
                SelectedQuotationId = dto.SelectedQuotationId,
                SupplierId = Guid.Empty,
                Quantity = dto.Quantity,
                Unit = dto.Unit,
                UnitPrice = 0,
                TotalAmount = 0,
                DeliveryLocation = dto.DeliveryLocation,
                Status = "Pending",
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

        public async Task<List<Order>> GetOrdersByFarmerAsync(Guid farmerId)
        {
            return await _context.Orders
                .Where(o => o.FarmerId == farmerId)
                .OrderByDescending(o => o.CreatedAtUtc)
                .ToListAsync();
        }
    }
}