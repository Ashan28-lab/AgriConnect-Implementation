
using Microsoft.EntityFrameworkCore;
using AgriConnect.FarmerService.Data;
using AgriConnect.FarmerService.DTOs;
using AgriConnect.FarmerService.Entities;
using AgriConnect.FarmerService.Interfaces;

namespace AgriConnect.FarmerService.Services
{
    public class FarmerService : IFarmerService
    {
        private readonly FarmerDbContext _context;

        public FarmerService(FarmerDbContext context)
        {
            _context = context;
        }

        public async Task<Farmer> CreateFarmerAsync(
            FarmerCreateDto dto)
        {
            var farmer = new Farmer
            {
                FullName = dto.FullName,
                Email = dto.Email,
                PhoneNumber = dto.PhoneNumber,
                Address = dto.Address,
                CreatedAtUtc = DateTime.UtcNow
            };

            _context.Farmers.Add(farmer);
            await _context.SaveChangesAsync();

            return farmer;
        }

        public async Task<SupplyRequest> CreateSupplyRequestAsync(
            SupplyRequestCreateDto dto)
        {
            var farmerExists = await _context.Farmers
                .AnyAsync(f => f.Id == dto.FarmerId);

            if (!farmerExists)
            {
                throw new InvalidOperationException(
                    "Farmer not found.");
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

            return supplyRequest;
        }

        public async Task<IReadOnlyList<SupplyRequest>>
            GetSupplyRequestsAsync(Guid farmerId)
        {
            return await _context.SupplyRequests
                .Where(r => r.FarmerId == farmerId)
                .ToListAsync();
        }

        public async Task<CropListing> CreateCropListingAsync(
            CropListingCreateDto dto)
        {
            var farmerExists = await _context.Farmers
                .AnyAsync(f => f.Id == dto.FarmerId);

            if (!farmerExists)
            {
                throw new InvalidOperationException(
                    "Farmer not found.");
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
                HarvestDate = dto.HarvestDate,
                Status = "Available",
                CreatedAtUtc = DateTime.UtcNow
            };

            _context.CropListings.Add(cropListing);
            await _context.SaveChangesAsync();

            return cropListing;
        }

        public async Task<IReadOnlyList<CropListing>>
            GetCropListingsAsync()
        {
            return await _context.CropListings
                .ToListAsync();
        }

        public async Task<Order> ConfirmOrderAsync(
            OrderCreateDto dto)
        {
            var farmerExists = await _context.Farmers
                .AnyAsync(f => f.Id == dto.FarmerId);

            if (!farmerExists)
            {
                throw new InvalidOperationException(
                    "Farmer not found.");
            }

            var order = new Order
            {
                FarmerId = dto.FarmerId,
                SupplyRequestId = dto.SupplyRequestId,
                SelectedQuotationId = dto.SelectedQuotationId,
                SupplierId = Guid.Empty,
                Quantity = dto.Quantity,
                Unit = dto.Unit,
                UnitPrice = 0,
                TotalAmount = 0,
                DeliveryLocation = dto.DeliveryLocation,
                Status = "Confirmed",
                CreatedAtUtc = DateTime.UtcNow
            };

            _context.Orders.Add(order);
            await _context.SaveChangesAsync();

            return order;
        }
    }
}
