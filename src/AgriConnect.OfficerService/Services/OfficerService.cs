
using System.Net.Http.Json;
using Microsoft.EntityFrameworkCore;
using AgriConnect.OfficerService.Data;
using AgriConnect.OfficerService.DTOs;
using AgriConnect.OfficerService.Entities;
using AgriConnect.OfficerService.Interfaces;

namespace AgriConnect.OfficerService.Services;

public class OfficerService : IOfficerService
{
    private readonly OfficerDbContext _context;
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly ILogger<OfficerService> _logger;

    public OfficerService(
        OfficerDbContext context,
        IHttpClientFactory httpClientFactory,
        ILogger<OfficerService> logger)
    {
        _context = context;
        _httpClientFactory = httpClientFactory;
        _logger = logger;
    }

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
    // Get all officers for Admin Service
    public async Task<IReadOnlyList<Officer>> GetAllOfficersAsync()
    {
        return await _context.Officers
            .AsNoTracking()
            .OrderBy(o => o.FullName)
            .ToListAsync();
    }

    // Update Officer account status
public async Task<Officer?> UpdateOfficerStatusAsync(
    Guid officerId,
    bool isActive)
{
    var officer = await _context.Officers
        .FirstOrDefaultAsync(o => o.Id == officerId);

    if (officer == null)
    {
        return null;
    }

    officer.IsActive = isActive;

    await _context.SaveChangesAsync();

    return officer;
}

    // Existing request-level review.
    public async Task<RequestReview> ReviewSupplyRequestAsync(
        RequestReviewCreateDto dto)
    {
        var officerExists = await _context.Officers
            .AnyAsync(o => o.Id == dto.OfficerId);

        if (!officerExists)
            throw new InvalidOperationException("Officer not found.");

        if (dto.SupplyRequestId == Guid.Empty)
            throw new ArgumentException(
                "A valid Supply Request ID is required.");

        var decision = NormalizeDecision(dto.Decision);

        if (decision == "Approved" || decision == "Rejected")
        {
            var client = _httpClientFactory.CreateClient("FarmerService");

            var response = await client.PutAsJsonAsync(
                $"api/SupplyRequest/by-id/{dto.SupplyRequestId}/status",
                new { Status = decision });

            if (!response.IsSuccessStatusCode)
            {
                var details = await response.Content.ReadAsStringAsync();

                throw new HttpRequestException(
                    $"Farmer Service status update failed: {details}");
            }
        }

        var review = new RequestReview
        {
            SupplyRequestId = dto.SupplyRequestId,
            OfficerId = dto.OfficerId,
            ComplianceStatus = dto.ComplianceStatus,
            Decision = decision,
            ReviewNotes = dto.ReviewNotes,
            ReviewedAtUtc = DateTime.UtcNow
        };

        await _context.RequestReviews.AddAsync(review);
        await _context.SaveChangesAsync();

        return review;
    }

    // New quotation-level review.
    public async Task<RequestReview> ReviewQuotationAsync(
        QuotationReviewCreateDto dto)
    {
        if (dto.QuotationId == Guid.Empty ||
            dto.SupplyRequestId == Guid.Empty ||
            dto.OfficerId == Guid.Empty)
        {
            throw new ArgumentException(
                "Quotation, Supply Request and Officer IDs are required.");
        }

        var officerExists = await _context.Officers
            .AnyAsync(o => o.Id == dto.OfficerId);

        if (!officerExists)
            throw new InvalidOperationException("Officer not found.");

        var decision = NormalizeDecision(dto.Decision);

        if (decision == "Pending")
            throw new ArgumentException(
                "A quotation review must be Approved or Rejected.");

        // Ask Supplier Service to update the quotation decision.
        var supplierClient =
            _httpClientFactory.CreateClient("SupplierService");

        var supplierResponse = await supplierClient.PutAsJsonAsync(
            $"api/Supplier/quotations/{dto.QuotationId}/status",
            new
            {
                Status = decision,
                ReviewNotes = dto.ReviewNotes,
                OfficerId = dto.OfficerId
            });

        if (!supplierResponse.IsSuccessStatusCode)
        {
            var details =
                await supplierResponse.Content.ReadAsStringAsync();

            throw new HttpRequestException(
                $"Supplier Service quotation update failed. " +
                $"HTTP {(int)supplierResponse.StatusCode}: {details}");
        }

        // Save the review only after Supplier Service accepts the decision.
        var review = new RequestReview
        {
            SupplyRequestId = dto.SupplyRequestId,
            QuotationId = dto.QuotationId,
            OfficerId = dto.OfficerId,
            ComplianceStatus = "Reviewed",
            Decision = decision,
            ReviewNotes = dto.ReviewNotes,
            ReviewedAtUtc = DateTime.UtcNow
        };

        await _context.RequestReviews.AddAsync(review);
        await _context.SaveChangesAsync();

        _logger.LogInformation(
            "Officer {OfficerId} {Decision} quotation {QuotationId}",
            dto.OfficerId,
            decision,
            dto.QuotationId);

        return review;
    }

    public async Task<IReadOnlyList<RequestReview>>
        GetReviewsByOfficerAsync(Guid officerId)
    {
        return await _context.RequestReviews
            .AsNoTracking()
            .Where(r => r.OfficerId == officerId)
            .OrderByDescending(r => r.CreatedAtUtc)
            .ToListAsync();
    }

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

    public async Task<IReadOnlyList<Recommendation>>
        GetRecommendationsForFarmerAsync(Guid farmerId)
    {
        return await _context.Recommendations
            .AsNoTracking()
            .Where(r => r.FarmerId == farmerId && r.IsPublished)
            .ToListAsync();
    }

    private static string NormalizeDecision(string? decision)
    {
        return (decision ?? string.Empty).Trim().ToLowerInvariant() switch
        {
            "pending" => "Pending",
            "approved" => "Approved",
            "rejected" => "Rejected",
            _ => throw new ArgumentException(
                "Decision must be Pending, Approved, or Rejected.")
        };
    }

    // Get submitted quotations from Supplier Service
    public async Task<IReadOnlyList<SupplierQuotationDto>>
        GetSubmittedQuotationsAsync()
    {
        var client = _httpClientFactory.CreateClient(
            "SupplierService");

        var response = await client.GetAsync(
            "api/Supplier/quotations/submitted");

        if (!response.IsSuccessStatusCode)
        {
            var errorDetails =
                await response.Content.ReadAsStringAsync();

            throw new HttpRequestException(
                $"Unable to retrieve submitted quotations. " +
                $"HTTP {(int)response.StatusCode}. {errorDetails}");
        }

        var quotations =
            await response.Content
                .ReadFromJsonAsync<List<SupplierQuotationDto>>();

        return quotations ?? new List<SupplierQuotationDto>();
    }

    // Officer approves or rejects a Supplier quotation
    public async Task<SupplierQuotationDto>
        ReviewSupplierQuotationAsync(
            Guid quotationId,
            QuotationReviewCreateDto dto)
    {
        if (quotationId == Guid.Empty)
        {
            throw new ArgumentException(
                "A valid quotation ID is required.");
        }

        var officerExists = await _context.Officers
            .AnyAsync(o => o.Id == dto.OfficerId);

        if (!officerExists)
        {
            throw new InvalidOperationException(
                "Officer not found.");
        }

        var status = dto.Status.Trim();

        if (!status.Equals(
                "Approved",
                StringComparison.OrdinalIgnoreCase) &&
            !status.Equals(
                "Rejected",
                StringComparison.OrdinalIgnoreCase))
        {
            throw new ArgumentException(
                "Status must be Approved or Rejected.");
        }

        var client = _httpClientFactory.CreateClient(
            "SupplierService");

        var requestData = new
        {
            OfficerId = dto.OfficerId,
            Status = status.Equals(
                "Approved",
                StringComparison.OrdinalIgnoreCase)
                ? "Approved"
                : "Rejected",
            ReviewNotes = dto.ReviewNotes
        };

        var response = await client.PutAsJsonAsync(
            $"api/Supplier/quotations/{quotationId}/status",
            requestData);

        if (!response.IsSuccessStatusCode)
        {
            var errorDetails =
                await response.Content.ReadAsStringAsync();

            throw new HttpRequestException(
                $"Supplier quotation review failed. " +
                $"HTTP {(int)response.StatusCode}. {errorDetails}");
        }

        var updatedQuotation =
            await response.Content
                .ReadFromJsonAsync<SupplierQuotationDto>();

        return updatedQuotation
            ?? throw new InvalidOperationException(
                "Supplier Service returned an empty response.");
    }

}
