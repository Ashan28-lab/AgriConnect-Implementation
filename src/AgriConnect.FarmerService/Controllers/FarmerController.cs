
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AgriConnect.FarmerService.Data;
using AgriConnect.FarmerService.DTOs;
using AgriConnect.FarmerService.Entities;

namespace AgriConnect.FarmerService.Controllers
{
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
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var existingFarmer = await _context.Farmers
                .AnyAsync(f => f.Email == dto.Email);

            if (existingFarmer)
            {
                return Conflict("A farmer with this email already exists.");
            }

            var farmer = new Farmer
            {
                Id = Guid.NewGuid(),
                FullName = dto.FullName,
                Email = dto.Email,
                PhoneNumber = dto.PhoneNumber,
                Address = dto.Address,
                CreatedAtUtc = DateTime.UtcNow
            };

            _context.Farmers.Add(farmer);

            await _context.SaveChangesAsync();

            return Ok(farmer);
        }
    }
}
