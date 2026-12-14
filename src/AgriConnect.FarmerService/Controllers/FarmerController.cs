
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AgriConnect.FarmerService.Data;
using AgriConnect.FarmerService.DTOs;
using AgriConnect.FarmerService.Entities;

namespace AgriConnect.FarmerService.Controllers;

[ApiController]
[Route("api/[controller]")]
public class FarmerController : ControllerBase
{
    private readonly FarmerDbContext _context;

    public FarmerController(FarmerDbContext context)
    {
        _context = context;
    }

    [HttpPost]
    public async Task<IActionResult> CreateFarmer(
        [FromBody] FarmerCreateDto dto)
    {
        var email = dto.Email.Trim().ToLowerInvariant();

        var existingFarmer = await _context.Farmers
            .AnyAsync(f => f.Email.ToLower() == email);

        if (existingFarmer)
        {
            return Conflict("A farmer with this email already exists.");
        }

        var farmer = new Farmer
        {
            Id = Guid.NewGuid(),
            FullName = dto.FullName.Trim(),
            Email = email,
            PhoneNumber = dto.PhoneNumber.Trim(),
            Address = dto.Address.Trim(),
            Region = dto.Region.Trim(),
            CreatedAtUtc = DateTime.UtcNow
        };

        _context.Farmers.Add(farmer);
        await _context.SaveChangesAsync();

        return CreatedAtAction(
            nameof(CreateFarmer),
            new { id = farmer.Id },
            farmer);
    }

        // Get all farmers for Admin Service
    [HttpGet]
    public async Task<IActionResult> GetAllFarmers()
    {
        var farmers = await _context.Farmers
            .AsNoTracking()
            .Select(f => new
            {
                PlatformUserId = f.Id,
                FullName = f.FullName,
                Email = f.Email,
                Role = "Farmer",
                Status = f.IsActive ? "Active" : "Inactive",
                SourceService = "Farmer",
                CreatedAtUtc = f.CreatedAtUtc
            })
            .ToListAsync();

        return Ok(farmers);
    }

    // Update farmer account status
[HttpPut("{id:guid}/status")]
public async Task<IActionResult> UpdateFarmerStatus(
    Guid id,
    [FromBody] bool isActive)
{
    var farmer = await _context.Farmers
        .FirstOrDefaultAsync(f => f.Id == id);

    if (farmer == null)
    {
        return NotFound("Farmer not found.");
    }

    farmer.IsActive = isActive;

    await _context.SaveChangesAsync();

    return Ok(new
    {
        Message = "Farmer status updated successfully.",
        FarmerId = farmer.Id,
        IsActive = farmer.IsActive
    });
}
}
