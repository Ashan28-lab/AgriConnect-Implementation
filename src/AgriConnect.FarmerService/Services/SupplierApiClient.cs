
using System.Net.Http.Json;
using AgriConnect.FarmerService.Entities;

namespace AgriConnect.FarmerService.Services;

public class SupplierApiClient
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<SupplierApiClient> _logger;

    public SupplierApiClient(
        HttpClient httpClient,
        ILogger<SupplierApiClient> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
    }

    public async Task<bool> SendSupplyRequestAsync(
        SupplyRequest request,
        Guid farmerId,
        string farmerName,
        string farmerRegion,
        CancellationToken cancellationToken = default)
    {
        var payload = new
        {
            supplyRequestId = request.Id,
            farmerId,
            farmerName,
            farmerRegion,
            itemName = request.ItemName,
            quantity = request.Quantity,
            unit = request.Unit,
            deliveryLocation = request.DeliveryLocation,
            preferredDeliveryDate = request.PreferredDeliveryDate
        };

        try
        {
            var response = await _httpClient.PostAsJsonAsync(
                "api/Supplier/incoming-requests",
                payload,
                cancellationToken);

            if (response.IsSuccessStatusCode)
                return true;

            var details = await response.Content.ReadAsStringAsync(
                cancellationToken);

            _logger.LogWarning(
                "Supplier API rejected request {RequestId}. Status: {Status}. Details: {Details}",
                request.Id,
                (int)response.StatusCode,
                details);

            return false;
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(
                ex,
                "Could not contact Supplier API for request {RequestId}",
                request.Id);

            return false;
        }
        catch (TaskCanceledException ex)
        {
            _logger.LogError(
                ex,
                "Supplier API timed out for request {RequestId}",
                request.Id);

            return false;
        }
    }
}
