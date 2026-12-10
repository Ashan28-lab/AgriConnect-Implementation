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

    [HttpPost]
    public async Task<IActionResult> CreateSupplier(
        SupplierCreateDto dto)
    {
        try
        {
            var result = await _supplierService.CreateSupplierAsync(dto);
            return Created("", result);
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
    }

    [HttpPost("inventory")]
    public async Task<IActionResult> AddInventoryItem(
        InventoryItemCreateDto dto)
    {
        try
        {
            var result = await _supplierService.AddInventoryItemAsync(dto);
            return Ok(result);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }

    [HttpGet("{supplierId:guid}/inventory")]
    public async Task<IActionResult> GetInventory(Guid supplierId)
    {
        var result = await _supplierService.GetInventoryAsync(supplierId);
        return Ok(result);
    }

    [HttpPost("quotations")]
    public async Task<IActionResult> CreateQuotation(
        QuotationCreateDto dto)
    {
        try
        {
            var result = await _supplierService.CreateQuotationAsync(dto);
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

    [HttpPost("deliveries")]
    public async Task<IActionResult> CreateDelivery(
        DeliveryCreateDto dto)
    {
        try
        {
            var result = await _supplierService.CreateDeliveryAsync(dto);
            return Ok(result);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }

    [HttpPut("deliveries/{deliveryId:guid}/status")]
    public async Task<IActionResult> UpdateDeliveryStatus(
        Guid deliveryId,
        DeliveryStatusUpdateDto dto)
    {
        try
        {
            var result = await _supplierService.UpdateDeliveryStatusAsync(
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

    [HttpGet("{supplierId:guid}/quotations")]
    public async Task<IActionResult> GetQuotations(Guid supplierId)
    {
        var result = await _supplierService.GetQuotationsBySupplierAsync(
            supplierId);

        return Ok(result);
    }
}