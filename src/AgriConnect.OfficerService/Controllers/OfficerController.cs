
using Microsoft.AspNetCore.Mvc;
using AgriConnect.OfficerService.DTOs;
using AgriConnect.OfficerService.Interfaces;

namespace AgriConnect.OfficerService.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OfficerController : ControllerBase
{
    private readonly IOfficerService _officerService;

    public OfficerController(IOfficerService officerService)
    {
        _officerService = officerService;
    }

    [HttpPost]
    public async Task<IActionResult> CreateOfficer(
        [FromBody] OfficerCreateDto dto)
    {
        var result = await _officerService.CreateOfficerAsync(dto);
        return Ok(result);
    }
    // Get all officers for Admin Service
[HttpGet]
public async Task<IActionResult> GetAllOfficers()
{
    var officers = await _officerService.GetAllOfficersAsync();

    var result = officers.Select(o => new
    {
        PlatformUserId = o.Id,
        FullName = o.FullName,
        Email = o.Email,
        Role = "Agriculture Officer",
        Status = o.IsActive ? "Active" : "Inactive",
        SourceService = "Officer",
        CreatedAtUtc = o.CreatedAtUtc
    });

    return Ok(result);
}

// Update Officer account status
[HttpPut("{id:guid}/status")]
public async Task<IActionResult> UpdateOfficerStatus(
    Guid id,
    [FromBody] bool isActive)
{
    var officer =
        await _officerService.UpdateOfficerStatusAsync(
            id, isActive);

    if (officer == null)
    {
        return NotFound("Officer not found.");
    }

    return Ok(new
    {
        Message = "Officer status updated successfully.",
        OfficerId = officer.Id,
        IsActive = officer.IsActive,
        Status = officer.IsActive ? "Active" : "Inactive"
    });
}

    [HttpPost("review")]
    public async Task<IActionResult> ReviewSupplyRequest(
        [FromBody] RequestReviewCreateDto dto)
    {
        try
        {
            var result =
                await _officerService.ReviewSupplyRequestAsync(dto);

            return Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (HttpRequestException ex)
        {
            return StatusCode(502, new { message = ex.Message });
        }
    }

    // New: review a specific Supplier quotation.
    [HttpPost("quotation-review")]
    public async Task<IActionResult> ReviewQuotation(
        [FromBody] QuotationReviewCreateDto dto)
    {
        try
        {
            var result =
                await _officerService.ReviewQuotationAsync(dto);

            return Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (HttpRequestException ex)
        {
            return StatusCode(502, new { message = ex.Message });
        }
    }

    [HttpGet("{officerId:guid}/reviews")]
    public async Task<IActionResult> GetReviews(Guid officerId)
    {
        var result =
            await _officerService.GetReviewsByOfficerAsync(officerId);

        return Ok(result);
    }

    [HttpPost("recommendation")]
    public async Task<IActionResult> CreateRecommendation(
        [FromBody] RecommendationCreateDto dto)
    {
        var result =
            await _officerService.CreateRecommendationAsync(dto);

        return Ok(result);
    }

    [HttpGet("farmer/{farmerId:guid}/recommendations")]
    public async Task<IActionResult> GetRecommendations(Guid farmerId)
    {
        var result =
            await _officerService.GetRecommendationsForFarmerAsync(farmerId);

        return Ok(result);
    }


    // Get submitted Supplier quotations for Officer review
    [HttpGet("quotations/submitted")]
    public async Task<IActionResult> GetSubmittedQuotations()
    {
        try
        {
            var result =
                await _officerService.GetSubmittedQuotationsAsync();

            return Ok(result);
        }
        catch (HttpRequestException ex)
        {
            return StatusCode(
                StatusCodes.Status502BadGateway,
                new { message = ex.Message });
        }
    }

    // Approve or reject a Supplier quotation
    [HttpPut("quotations/{quotationId:guid}/review")]
    public async Task<IActionResult> ReviewSupplierQuotation(
        Guid quotationId,
        [FromBody] QuotationReviewCreateDto dto)
    {
        try
        {
            var result =
                await _officerService.ReviewSupplierQuotationAsync(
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
        catch (HttpRequestException ex)
        {
            return StatusCode(
                StatusCodes.Status502BadGateway,
                new { message = ex.Message });
        }
    }

}
