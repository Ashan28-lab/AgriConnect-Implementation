
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using AgriConnect.OfficerService.DTOs;
using AgriConnect.OfficerService.Entities;

namespace AgriConnect.OfficerService.Interfaces;

public interface IOfficerService
{
    Task<Officer> CreateOfficerAsync(OfficerCreateDto dto);

    Task<RequestReview> ReviewSupplyRequestAsync(
        RequestReviewCreateDto dto);

    Task<IReadOnlyList<RequestReview>> GetReviewsByOfficerAsync(
        Guid officerId);

    Task<Recommendation> CreateRecommendationAsync(
        RecommendationCreateDto dto);

    Task<IReadOnlyList<Recommendation>>
        GetRecommendationsForFarmerAsync(Guid farmerId);
}
