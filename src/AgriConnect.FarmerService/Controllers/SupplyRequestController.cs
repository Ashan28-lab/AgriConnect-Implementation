
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AgriConnect.FarmerService.Data;
using AgriConnect.FarmerService.DTOs;
using AgriConnect.FarmerService.Entities;

namespace AgriConnect.FarmerService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SupplyRequestController : ControllerBase
    {
        private readonly FarmerDbContext _context;

        public SupplyRequestController(FarmerDbContext context)
        {
            _context = context;
        }

        // 1. Create a new supply request
        [HttpPost]
        public async Task<IActionResult> CreateSupplyRequest(
            [FromBody] SupplyRequestCreateDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var farmerExists = await _context.Farmers
                .AnyAsync(f => f.Id == dto.FarmerId);

            if (!farmerExists)
            {
                return NotFound("Farmer not found.");
            }

            var supplyRequest = new SupplyRequest
            {
                FarmerId = dto.FarmerId,
                ItemName = dto.ItemName,
                Quantity = dto.Quantity,
                Unit = dto.Unit,
                DeliveryLocation = dto.DeliveryLocation,
                PreferredDeliveryDate = dto.PreferredDeliveryDate,
                Status = "Pending",
                CreatedAtUtc = DateTime.UtcNow
            };

            _context.SupplyRequests.Add(supplyRequest);

            await _context.SaveChangesAsync();

            return Ok(supplyRequest);
        }

        // 2. Get all supply requests by farmer ID
        [HttpGet("{farmerId:guid}")]
        public async Task<IActionResult> GetSupplyRequests(Guid farmerId)
        {
            var requests = await _context.SupplyRequests
                .Where(r => r.FarmerId == farmerId)
                .ToListAsync();

            return Ok(requests);
        }

        // 3. Get a specific supply request by ID
        [HttpGet("by-id/{supplyRequestId:guid}")]
        public async Task<IActionResult> GetSupplyRequestById(
            Guid supplyRequestId)
        {
            var supplyRequest = await _context.SupplyRequests
                .FirstOrDefaultAsync(r => r.Id == supplyRequestId);

            if (supplyRequest == null)
            {
                return NotFound("Supply request not found.");
            }

            return Ok(supplyRequest);
        }

        // 4. Get all supply requests for Agriculture Officers
        [HttpGet("all")]
        public async Task<IActionResult> GetAllSupplyRequests()
        {
            var requests = await _context.SupplyRequests
                .ToListAsync();

            return Ok(requests);
        }

        // 5. Update supply request status after Officer decision
        [HttpPut("by-id/{supplyRequestId:guid}/status")]
        public async Task<IActionResult> UpdateSupplyRequestStatus(
            Guid supplyRequestId,
            [FromBody] SupplyRequestStatusUpdateDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var requestedStatus = dto.Status.Trim();

            string updatedStatus = requestedStatus.ToLowerInvariant() switch
            {
                "pending" => "Pending",
                "approved" => "Approved",
                "rejected" => "Rejected",
                _ => string.Empty
            };

            if (string.IsNullOrEmpty(updatedStatus))
            {
                return BadRequest(
                    "Status must be Pending, Approved, or Rejected.");
            }

            var supplyRequest = await _context.SupplyRequests
                .FirstOrDefaultAsync(r => r.Id == supplyRequestId);

            if (supplyRequest == null)
            {
                return NotFound("Supply request not found.");
            }

            supplyRequest.Status = updatedStatus;

            await _context.SaveChangesAsync();

            return Ok(supplyRequest);
        }
    }
}
