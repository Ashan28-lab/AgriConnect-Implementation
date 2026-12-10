
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AgriConnect.FarmerService.Data;
using AgriConnect.FarmerService.DTOs;
using AgriConnect.FarmerService.Entities;

namespace AgriConnect.FarmerService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CropListingController : ControllerBase
    {
        private readonly FarmerDbContext _context;

        public CropListingController(FarmerDbContext context)
        {
            _context = context;
        }

        // Create a new crop listing
        [HttpPost]
        public async Task<IActionResult> CreateCropListing(
            [FromBody] CropListingCreateDto dto)
        {
            var farmerExists = await _context.Farmers
                .AnyAsync(f => f.Id == dto.FarmerId);

            if (!farmerExists)
            {
                return NotFound("Farmer not found.");
            }

            var cropListing = new CropListing
            {
                FarmerId = dto.FarmerId,
                CropName = dto.CropName,
                Description = dto.Description,
                QuantityAvailable = dto.QuantityAvailable,
                Unit = dto.Unit,
                PricePerUnit = dto.PricePerUnit,
                Location = dto.Location,
                HarvestDate = dto.HarvestDate
            };

            _context.CropListings.Add(cropListing);
            await _context.SaveChangesAsync();

            return CreatedAtAction(
                nameof(GetCropListingById),
                new { id = cropListing.Id },
                cropListing);
        }

        // Get all crop listings
        [HttpGet]
        public async Task<IActionResult> GetAllCropListings()
        {
            var listings = await _context.CropListings
                .AsNoTracking()
                .ToListAsync();

            return Ok(listings);
        }

        // Get crop listings by farmer
        [HttpGet("farmer/{farmerId:guid}")]
        public async Task<IActionResult> GetCropListingsByFarmer(
            Guid farmerId)
        {
            var listings = await _context.CropListings
                .AsNoTracking()
                .Where(c => c.FarmerId == farmerId)
                .ToListAsync();

            return Ok(listings);
        }

        // Get a crop listing by ID
        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetCropListingById(Guid id)
        {
            var listing = await _context.CropListings
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.Id == id);

            if (listing == null)
            {
                return NotFound("Crop listing not found.");
            }

            return Ok(listing);
        }
    }
}
