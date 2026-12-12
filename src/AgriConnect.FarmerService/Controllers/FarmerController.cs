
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
}
