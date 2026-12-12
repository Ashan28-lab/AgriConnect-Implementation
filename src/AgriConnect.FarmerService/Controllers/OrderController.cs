
using AgriConnect.FarmerService.DTOs;
using AgriConnect.FarmerService.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace AgriConnect.FarmerService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrderController : ControllerBase
    {
        private readonly IOrderService _orderService;

        public OrderController(IOrderService orderService)
        {
            _orderService = orderService;
        }

        [HttpPost]
        public async Task<IActionResult> CreateOrder(
            [FromBody] OrderCreateDto dto)
        {
            try
            {
                var order = await _orderService.CreateOrderAsync(dto);
                return Ok(order);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetOrderById(Guid id)
        {
            var order = await _orderService.GetOrderByIdAsync(id);

            if (order == null)
                return NotFound(new { message = "Order not found." });

            return Ok(order);
        }

        [HttpGet("farmer/{farmerId:guid}")]
        public async Task<IActionResult> GetOrdersByFarmer(
            Guid farmerId)
        {
            var orders =
                await _orderService.GetOrdersByFarmerAsync(farmerId);

            return Ok(orders);
        }

        [HttpGet("supply-request/{supplyRequestId:guid}/approved-quotations")]
        public async Task<IActionResult> GetApprovedQuotations(
            Guid supplyRequestId)
        {
            try
            {
                var quotations =
                    await _orderService.GetApprovedQuotationsAsync(
                        supplyRequestId);

                return Ok(quotations);
            }
            catch (InvalidOperationException ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }
    }
}
