
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AgriConnect.FarmerService.Data;
using AgriConnect.FarmerService.DTOs;
using AgriConnect.FarmerService.Entities;
using AgriConnect.FarmerService.Services;

namespace AgriConnect.FarmerService.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SupplyRequestController : ControllerBase
{
    private readonly FarmerDbContext _context;
    private readonly SupplierApiClient _supplierApiClient;
    private readonly ILogger<SupplyRequestController> _logger;

    public SupplyRequestController(
        FarmerDbContext context,
        SupplierApiClient supplierApiClient,
        ILogger<SupplyRequestController> logger)
    {
        _context = context;
        _supplierApiClient = supplierApiClient;
        _logger = logger;
    }

    // Create a request and send it to matching suppliers.
    [HttpPost]
    public async Task<IActionResult> CreateSupplyRequest(
        [FromBody] SupplyRequestCreateDto dto,
        CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var farmer = await _context.Farmers
            .FirstOrDefaultAsync(
                f => f.Id == dto.FarmerId,
                cancellationToken);

        if (farmer == null)
            return NotFound("Farmer not found.");

        if (string.IsNullOrWhiteSpace(farmer.Region))
            return BadRequest(
                "Please add the farmer's region before creating a supply request.");

        var supplyRequest = new SupplyRequest
        {
            Id = Guid.NewGuid(),
            FarmerId = farmer.Id,
            ItemName = dto.ItemName.Trim(),
            Quantity = dto.Quantity,
            Unit = dto.Unit.Trim(),
            DeliveryLocation = dto.DeliveryLocation.Trim(),
            PreferredDeliveryDate = dto.PreferredDeliveryDate,
            Status = "Pending",
            CreatedAtUtc = DateTime.UtcNow
        };

        _context.SupplyRequests.Add(supplyRequest);

        await _context.SaveChangesAsync(cancellationToken);

        var sentToSuppliers =
            await _supplierApiClient.SendSupplyRequestAsync(
                supplyRequest,
                farmer.Id,
                farmer.FullName,
                farmer.Region,
                cancellationToken);

        if (!sentToSuppliers)
        {
            _logger.LogWarning(
                "Supply request {RequestId} was saved but could not be sent to Supplier Service.",
                supplyRequest.Id);
        }

        return CreatedAtAction(
            nameof(GetSupplyRequestById),
            new { supplyRequestId = supplyRequest.Id },
            new
            {
                supplyRequest,
                supplierDispatch = new
                {
                    Success = sentToSuppliers,
                    Message = sentToSuppliers
                        ? "Supply request sent to Supplier Service."
                        : "Supply request saved. Supplier dispatch failed; retry it after checking Supplier Service."
                }
            });
    }

    // Retry sending a previously saved request.
    [HttpPost("by-id/{supplyRequestId:guid}/dispatch")]
    public async Task<IActionResult> RetryDispatch(
        Guid supplyRequestId,
        CancellationToken cancellationToken)
    {
        var request = await _context.SupplyRequests
            .FirstOrDefaultAsync(
                r => r.Id == supplyRequestId,
                cancellationToken);

        if (request == null)
            return NotFound("Supply request not found.");

        var farmer = await _context.Farmers
            .FirstOrDefaultAsync(
                f => f.Id == request.FarmerId,
                cancellationToken);

        if (farmer == null)
            return NotFound("Farmer not found.");

        if (string.IsNullOrWhiteSpace(farmer.Region))
            return BadRequest("Farmer region is missing.");

        var success = await _supplierApiClient.SendSupplyRequestAsync(
            request,
            farmer.Id,
            farmer.FullName,
            farmer.Region,
            cancellationToken);

        if (!success)
        {
            return StatusCode(
                StatusCodes.Status502BadGateway,
                new
                {
                    Message = "Supplier Service could not receive the request.",
                    SupplyRequestId = request.Id
                });
        }

        return Ok(new
        {
            Message = "Supply request successfully sent to Supplier Service.",
            SupplyRequestId = request.Id
        });
    }

    // Get requests belonging to a farmer.
    [HttpGet("{farmerId:guid}")]
    public async Task<IActionResult> GetSupplyRequests(
        Guid farmerId,
        CancellationToken cancellationToken)
    {
        var requests = await _context.SupplyRequests
            .Where(r => r.FarmerId == farmerId)
            .OrderByDescending(r => r.CreatedAtUtc)
            .ToListAsync(cancellationToken);

        return Ok(requests);
    }

    // Get one request by ID.
    [HttpGet("by-id/{supplyRequestId:guid}")]
    public async Task<IActionResult> GetSupplyRequestById(
        Guid supplyRequestId,
        CancellationToken cancellationToken)
    {
        var request = await _context.SupplyRequests
            .FirstOrDefaultAsync(
                r => r.Id == supplyRequestId,
                cancellationToken);

        if (request == null)
            return NotFound("Supply request not found.");

        return Ok(request);
    }

    // Get all requests for Agriculture Officers.
    [HttpGet("all")]
    public async Task<IActionResult> GetAllSupplyRequests(
        CancellationToken cancellationToken)
    {
        var requests = await _context.SupplyRequests
            .OrderByDescending(r => r.CreatedAtUtc)
            .ToListAsync(cancellationToken);

        return Ok(requests);
    }

    // Update request status after Officer decision.
    [HttpPut("by-id/{supplyRequestId:guid}/status")]
    public async Task<IActionResult> UpdateSupplyRequestStatus(
        Guid supplyRequestId,
        [FromBody] SupplyRequestStatusUpdateDto dto,
        CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var requestedStatus = dto.Status.Trim();

        var updatedStatus = requestedStatus.ToLowerInvariant() switch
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

        var request = await _context.SupplyRequests
            .FirstOrDefaultAsync(
                r => r.Id == supplyRequestId,
                cancellationToken);

        if (request == null)
            return NotFound("Supply request not found.");

        request.Status = updatedStatus;

        await _context.SaveChangesAsync(cancellationToken);

        return Ok(request);
    }
}
