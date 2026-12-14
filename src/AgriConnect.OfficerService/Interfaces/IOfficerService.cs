
using AgriConnect.OfficerService.DTOs;
using AgriConnect.OfficerService.Entities;

namespace AgriConnect.OfficerService.Interfaces;

public interface IOfficerService
{
    Task<Officer> CreateOfficerAsync(OfficerCreateDto dto);

    Task<RequestReview> ReviewSupplyRequestAsync(
        RequestReviewCreateDto dto);

    Task<RequestReview> ReviewQuotationAsync(
        QuotationReviewCreateDto dto);

    Task<IReadOnlyList<RequestReview>> GetReviewsByOfficerAsync(
        Guid officerId);

    Task<Recommendation> CreateRecommendationAsync(
        RecommendationCreateDto dto);

    Task<IReadOnlyList<Recommendation>>
        GetRecommendationsForFarmerAsync(Guid farmerId);

    
    Task<IReadOnlyList<SupplierQuotationDto>>
        GetSubmittedQuotationsAsync();

    Task<SupplierQuotationDto> ReviewSupplierQuotationAsync(
        Guid quotationId,
        QuotationReviewCreateDto dto);
    Task<IReadOnlyList<Officer>> GetAllOfficersAsync();
    Task<Officer?> UpdateOfficerStatusAsync(
    Guid officerId,
    bool isActive);
}
