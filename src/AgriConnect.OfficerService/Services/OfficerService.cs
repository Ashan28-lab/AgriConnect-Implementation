
using Microsoft.EntityFrameworkCore;
using System.Net.Http.Json;
using AgriConnect.OfficerService.Data;
using AgriConnect.OfficerService.DTOs;
using AgriConnect.OfficerService.Entities;
using AgriConnect.OfficerService.Interfaces;

namespace AgriConnect.OfficerService.Services;

public class OfficerService : IOfficerService
{
    private readonly OfficerDbContext _context;
    private readonly IHttpClientFactory _httpClientFactory;

    public OfficerService(
        OfficerDbContext context,
        IHttpClientFactory httpClientFactory)
    {
        _context = context;
        _httpClientFactory = httpClientFactory;
    }

    // 1. Create a new Officer
    public async Task<Officer> CreateOfficerAsync(
        OfficerCreateDto dto)
    {
        var officer = new Officer
        {
            FullName = dto.FullName,
            Email = dto.Email,
            PhoneNumber = dto.PhoneNumber,
            Region = dto.Region
        };

        await _context.Officers.AddAsync(officer);
        await _context.SaveChangesAsync();

        return officer;
    }

    // 2. Review a Farmer Supply Request
    //    Also update the status in Farmer Service
    public async Task<RequestReview> ReviewSupplyRequestAsync(
        RequestReviewCreateDto dto)
    {
        var officerExists = await _context.Officers
            .AnyAsync(o => o.Id == dto.OfficerId);

        if (!officerExists)
        {
            throw new InvalidOperationException(
                "Officer not found.");
        }

        if (dto.SupplyRequestId == Guid.Empty)
        {
            throw new ArgumentException(
                "A valid Supply Request ID is required.");
        }

        var decision = (dto.Decision ?? string.Empty).Trim();

        string normalizedDecision = decision.ToLowerInvariant() switch
        {
            "pending" => "Pending",
            "approved" => "Approved",
            "rejected" => "Rejected",
            _ => string.Empty
        };

        if (string.IsNullOrEmpty(normalizedDecision))
        {
            throw new ArgumentException(
                "Decision must be Pending, Approved, or Rejected.");
        }

        // Update Farmer Database when decision is Approved or Rejected
        // Pending decisions do not change the Farmer request status.
        if (normalizedDecision == "Approved" ||
            normalizedDecision == "Rejected")
        {
            var client = _httpClientFactory.CreateClient(
                "FarmerService");

            var statusData = new
            {
                Status = normalizedDecision
            };

            var response = await client.PutAsJsonAsync(
                $"api/SupplyRequest/by-id/{dto.SupplyRequestId}/status",
                statusData);

            if (!response.IsSuccessStatusCode)
            {
                var errorDetails =
                    await response.Content.ReadAsStringAsync();

                throw new HttpRequestException(
                    $"Farmer Service status update failed. " +
                    $"HTTP {(int)response.StatusCode}. {errorDetails}",
                    null,
                    response.StatusCode);
            }
        }

        // Save the review in Officer Database
        var review = new RequestReview
        {
            SupplyRequestId = dto.SupplyRequestId,
            OfficerId = dto.OfficerId,
            ComplianceStatus = dto.ComplianceStatus,
            Decision = normalizedDecision,
            ReviewNotes = dto.ReviewNotes,
            ReviewedAtUtc = DateTime.UtcNow
        };

        await _context.RequestReviews.AddAsync(review);
        await _context.SaveChangesAsync();

        return review;
    }

    // 3. Get all reviews by Officer ID
    public async Task<IReadOnlyList<RequestReview>>
        GetReviewsByOfficerAsync(Guid officerId)
    {
        return await _context.RequestReviews
            .AsNoTracking()
            .Where(r => r.OfficerId == officerId)
            .ToListAsync();
    }

    // 4. Create a Recommendation for a Farmer
    public async Task<Recommendation> CreateRecommendationAsync(
        RecommendationCreateDto dto)
    {
        var recommendation = new Recommendation
        {
            OfficerId = dto.OfficerId,
            FarmerId = dto.FarmerId,
            Title = dto.Title,
            Message = dto.Message,
            Category = dto.Category
        };

        await _context.Recommendations.AddAsync(recommendation);
        await _context.SaveChangesAsync();

        return recommendation;
    }

    // 5. Get published Recommendations for a Farmer
    public async Task<IReadOnlyList<Recommendation>>
        GetRecommendationsForFarmerAsync(Guid farmerId)
    {
        return await _context.Recommendations
            .AsNoTracking()
            .Where(r => r.FarmerId == farmerId && r.IsPublished)
            .ToListAsync();
    }
}
