
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using AgriConnect.FarmerService.DTOs;
using AgriConnect.FarmerService.Entities;

namespace AgriConnect.FarmerService.Interfaces;

public interface IFarmerService
{
    Task<Farmer> CreateFarmerAsync(FarmerCreateDto dto);

    Task<SupplyRequest> CreateSupplyRequestAsync(
        SupplyRequestCreateDto dto);

    Task<IReadOnlyList<SupplyRequest>> GetSupplyRequestsAsync(
        Guid farmerId);

    Task<CropListing> CreateCropListingAsync(
        CropListingCreateDto dto);

    Task<IReadOnlyList<CropListing>> GetCropListingsAsync();

    Task<Order> ConfirmOrderAsync(OrderCreateDto dto);
}
