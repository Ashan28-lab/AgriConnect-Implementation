using Microsoft.AspNetCore.Mvc;
using AgriConnect.SupplierService.DTOs;
using AgriConnect.SupplierService.Interfaces;

namespace AgriConnect.SupplierService.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SupplierController : ControllerBase
{
    private readonly ISupplierService _supplierService;

    public SupplierController(ISupplierService supplierService)
    {
        _supplierService = supplierService;
    }

    // Create Supplier
    [HttpPost]
    public async Task<IActionResult> CreateSupplier(
        [FromBody] SupplierCreateDto dto)
    {
        try
        {
            var result =
                await _supplierService.CreateSupplierAsync(dto);

            return Created("", result);
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
    }
    // Get Supplier by Email
[HttpGet("by-email")]
public async Task<IActionResult> GetSupplierByEmail(
    [FromQuery] string email)
{
    if (string.IsNullOrWhiteSpace(email))
        return BadRequest(new { message = "Email is required." });

    var supplier = await _supplierService.GetSupplierByEmailAsync(email);

    if (supplier == null)
        return NotFound(new { message = "Supplier not found." });

    return Ok(supplier);
}

// Get all suppliers for Admin Service
[HttpGet]
public async Task<IActionResult> GetAllSuppliers()
{
    var suppliers = await _supplierService.GetAllSuppliersAsync();

    var result = suppliers.Select(s => new
    {
        PlatformUserId = s.Id,
        FullName = s.ContactPerson,
        Email = s.Email,
        Role = "Supplier",
        Status = "Active",
        SourceService = "Supplier",
        CreatedAtUtc = s.CreatedAtUtc
    });

    return Ok(result);
}
// Update Supplier account status
[HttpPut("{id:guid}/status")]
public async Task<IActionResult> UpdateSupplierStatus(
    Guid id,
    [FromBody] bool isActive)
{
    var supplier =
        await _supplierService.UpdateSupplierStatusAsync(
            id, isActive);

    if (supplier == null)
    {
        return NotFound("Supplier not found.");
    }

    return Ok(new
    {
        Message = "Supplier status updated successfully.",
        SupplierId = supplier.Id,
        IsActive = supplier.IsActive,
        Status = supplier.IsActive ? "Active" : "Inactive",
    });
}

    // Add Inventory
    [HttpPost("inventory")]
    public async Task<IActionResult> AddInventoryItem(
        [FromBody] InventoryItemCreateDto dto)
    {
        try
        {
            var result =
                await _supplierService.AddInventoryItemAsync(dto);

            return Ok(result);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }

    // Get Supplier Inventory
    [HttpGet("{supplierId:guid}/inventory")]
    public async Task<IActionResult> GetInventory(Guid supplierId)
    {
        var result =
            await _supplierService.GetInventoryAsync(supplierId);

        return Ok(result);
    }

    // Create Quotation
    [HttpPost("quotations")]
    public async Task<IActionResult> CreateQuotation(
        [FromBody] QuotationCreateDto dto)
    {
        try
        {
            var result =
                await _supplierService.CreateQuotationAsync(dto);

            return Ok(result);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    // Get Quotations by Supplier
    [HttpGet("{supplierId:guid}/quotations")]
    public async Task<IActionResult> GetQuotations(Guid supplierId)
    {
        var result =
            await _supplierService.GetQuotationsBySupplierAsync(
                supplierId);

        return Ok(result);
    }

    // Officer approves or rejects a quotation
    [HttpPut("quotations/{quotationId:guid}/status")]
    public async Task<IActionResult> UpdateQuotationStatus(
        Guid quotationId,
        [FromBody] QuotationStatusUpdateDto dto)
    {
        try
        {
            var result =
                await _supplierService.UpdateQuotationStatusAsync(
                    quotationId, dto);

            return Ok(result);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
    }

    // Farmer retrieves approved quotations
    [HttpGet("requests/{supplyRequestId:guid}/approved-quotations")]
    public async Task<IActionResult> GetApprovedQuotations(
        Guid supplyRequestId)
    {
        try
        {
            var result =
                await _supplierService.GetApprovedQuotationsAsync(
                    supplyRequestId);

            return Ok(result);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    // Create Delivery
    [HttpPost("deliveries")]
    public async Task<IActionResult> CreateDelivery(
        [FromBody] DeliveryCreateDto dto)
    {
        try
        {
            var result =
                await _supplierService.CreateDeliveryAsync(dto);

            return Ok(result);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }

    // Update Delivery Status
    [HttpPut("deliveries/{deliveryId:guid}/status")]
    public async Task<IActionResult> UpdateDeliveryStatus(
        Guid deliveryId,
        [FromBody] DeliveryStatusUpdateDto dto)
    {
        try
        {
            var result =
                await _supplierService.UpdateDeliveryStatusAsync(
                    deliveryId, dto);

            return Ok(result);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    // Get Deliveries by Supplier
    [HttpGet("{supplierId:guid}/deliveries")]
    public async Task<IActionResult> GetDeliveries(Guid supplierId)
    {
        var result =
            await _supplierService.GetDeliveriesBySupplierAsync(
                supplierId);

        return Ok(result);
    }

    // Farmer Service sends a Supply Request
    [HttpPost("incoming-requests")]
    public async Task<IActionResult> ReceiveIncomingRequest(
        [FromBody] IncomingSupplyRequestCreateDto dto)
    {
        try
        {
            var result =
                await _supplierService.ReceiveIncomingRequestAsync(dto);

            if (result.Count == 0)
            {
                return NotFound(new
                {
                    message =
                        "No suppliers were found in the farmer's region."
                });
            }

            return Ok(result);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    // Supplier views incoming requests
    [HttpGet("{supplierId:guid}/incoming-requests")]
    public async Task<IActionResult> GetIncomingRequests(
        Guid supplierId)
    {
        try
        {
            var result =
                await _supplierService.GetIncomingRequestsAsync(
                    supplierId);

            return Ok(result);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }

    // Officer retrieves submitted quotations
    [HttpGet("quotations/submitted")]
    public async Task<IActionResult> GetSubmittedQuotations()
    {
        var result =
            await _supplierService.GetSubmittedQuotationsAsync();

        return Ok(result);
    }

    // Admin retrieves ALL incoming supply requests
    [HttpGet("admin/incoming-requests")]
    public async Task<IActionResult> GetAllIncomingRequests()
    {
        var result =
            await _supplierService.GetAllIncomingRequestsAsync();

        return Ok(result);
    }

    // Admin retrieves ALL deliveries
    [HttpGet("admin/deliveries")]
    public async Task<IActionResult> GetAllDeliveries()
    {
        var result =
            await _supplierService.GetAllDeliveriesAsync();

        return Ok(result);
    }
}