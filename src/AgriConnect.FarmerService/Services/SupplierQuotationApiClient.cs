
using System.Net.Http.Json;
using AgriConnect.FarmerService.DTOs;

namespace AgriConnect.FarmerService.Services;

public class SupplierQuotationApiClient
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<SupplierQuotationApiClient> _logger;

    public SupplierQuotationApiClient(
        HttpClient httpClient,
        ILogger<SupplierQuotationApiClient> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
    }

    public async Task<List<ApprovedQuotationDto>>
        GetApprovedQuotationsAsync(Guid supplyRequestId)
    {
        try
        {
            var result = await _httpClient.GetFromJsonAsync<
                List<ApprovedQuotationDto>>(
                $"api/Supplier/requests/{supplyRequestId}/approved-quotations");

            return result ?? new List<ApprovedQuotationDto>();
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(
                ex,
                "Could not retrieve approved quotations for request {RequestId}",
                supplyRequestId);

            throw new InvalidOperationException(
                "Unable to retrieve approved quotations from Supplier Service.");
        }
    }
}
