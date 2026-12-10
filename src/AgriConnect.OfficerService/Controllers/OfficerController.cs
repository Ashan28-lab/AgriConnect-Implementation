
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

    [HttpPost("review")]
    public async Task<IActionResult> ReviewSupplyRequest(
        [FromBody] RequestReviewCreateDto dto)
    {
        var result = await _officerService.ReviewSupplyRequestAsync(dto);
        return Ok(result);
    }

    [HttpGet("{officerId:guid}/reviews")]
    public async Task<IActionResult> GetReviews(Guid officerId)
    {
        var result = await _officerService.GetReviewsByOfficerAsync(officerId);
        return Ok(result);
    }

    [HttpPost("recommendation")]
    public async Task<IActionResult> CreateRecommendation(
        [FromBody] RecommendationCreateDto dto)
    {
        var result = await _officerService.CreateRecommendationAsync(dto);
        return Ok(result);
    }

    [HttpGet("farmer/{farmerId:guid}/recommendations")]
    public async Task<IActionResult> GetRecommendations(Guid farmerId)
    {
        var result = await _officerService.GetRecommendationsForFarmerAsync(farmerId);
        return Ok(result);
    }
}
