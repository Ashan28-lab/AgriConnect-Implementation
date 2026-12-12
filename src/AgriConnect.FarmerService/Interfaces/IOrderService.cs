
using AgriConnect.FarmerService.DTOs;
using AgriConnect.FarmerService.Entities;

namespace AgriConnect.FarmerService.Interfaces
{
    public interface IOrderService
    {
        Task<Order> CreateOrderAsync(OrderCreateDto dto);

        Task<Order?> GetOrderByIdAsync(Guid id);

        Task<List<Order>> GetOrdersByFarmerAsync(Guid farmerId);

        Task<List<ApprovedQuotationDto>>
            GetApprovedQuotationsAsync(Guid supplyRequestId);
    }
}
