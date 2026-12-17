using System.Net.Http.Json;
using System.Net.Http;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;

using AgriConnect.AdminService.Data;
using AgriConnect.AdminService.DTOs;
using AgriConnect.AdminService.Entities;
using AgriConnect.AdminService.Interfaces;

namespace AgriConnect.AdminService.Services;

public class AdminService : IAdminService
{
    private readonly AdminDbContext _context;
    private readonly IHttpClientFactory _httpClientFactory;

    public AdminService(
        AdminDbContext context,
        IHttpClientFactory httpClientFactory)
    {
        _context = context;
        _httpClientFactory = httpClientFactory;
    }

    // 1. CREATE USER ACCOUNT
    public async Task<UserAccount> CreateUserAccountAsync(
        UserAccountCreateDto dto)
    {
        var existingUser = await _context.UserAccounts
            .FirstOrDefaultAsync(u =>
                u.PlatformUserId == dto.PlatformUserId ||
                u.Email == dto.Email);

        if (existingUser != null)
            throw new InvalidOperationException(
                "User account already exists.");

        var user = new UserAccount
        {
            PlatformUserId = dto.PlatformUserId,
            FullName = dto.FullName,
            Email = dto.Email,
            Role = dto.Role,
            Status = "Active",
            CreatedAtUtc = DateTime.UtcNow
        };

        _context.UserAccounts.Add(user);

        _context.AuditLogs.Add(new AuditLog
        {
            AdminUserId = Guid.Empty,
            Action = "User Account Created",
            TargetType = "UserAccount",
            TargetId = user.Id,
            Description = $"Created account for {user.FullName}",
            CreatedAtUtc = DateTime.UtcNow
        });

        await _context.SaveChangesAsync();

        return user;
    }

    // 2. GET ADMIN USER ACCOUNTS
    public async Task<IReadOnlyList<UserAccount>>
        GetUserAccountsAsync()
    {
        return await _context.UserAccounts
            .AsNoTracking()
            .OrderBy(u => u.FullName)
            .ToListAsync();
    }

    // 3. UPDATE USER STATUS
    public async Task<UserStatusUpdateResponseDto> UpdateUserStatusAsync(
        Guid userId,
        UserStatusUpdateDto dto)
    {
        var allowedStatuses = new[]
        {
            "Active",
            "Inactive",
            "Suspended"
        };

        var requestedStatus = dto.NewStatus?.Trim();

        var newStatus = allowedStatuses.FirstOrDefault(
            status => status.Equals(
                requestedStatus,
                StringComparison.OrdinalIgnoreCase));

        if (newStatus == null)
        {
            throw new ArgumentException(
                "Status must be Active, Inactive or Suspended.");
        }

        var source = dto.SourceService?.Trim();

        if (string.IsNullOrWhiteSpace(source))
        {
            throw new ArgumentException(
                "SourceService is required.");
        }

        // Update Farmer status
        if (source.Equals("Farmer", StringComparison.OrdinalIgnoreCase))
        {
            if (newStatus == "Suspended")
            {
                throw new ArgumentException(
                    "Farmer service supports only Active or Inactive status.");
            }

            var client = _httpClientFactory.CreateClient("FarmerService");

            var response = await client.PutAsJsonAsync(
                $"api/Farmer/{userId}/status",
                newStatus == "Active");

            if (!response.IsSuccessStatusCode)
            {
                throw new InvalidOperationException(
                    $"Farmer status update failed. HTTP Status: {(int)response.StatusCode}");
            }

            return new UserStatusUpdateResponseDto
            {
                PlatformUserId = userId,
                SourceService = "Farmer",
                NewStatus = newStatus,
                UpdatedAtUtc = DateTime.UtcNow
            };
        }

        // Update Supplier status
        if (source.Equals("Supplier", StringComparison.OrdinalIgnoreCase))
        {
            if (newStatus == "Suspended")
            {
                throw new ArgumentException(
                    "Supplier service supports only Active or Inactive status.");
            }

            var client = _httpClientFactory.CreateClient("SupplierService");

            var response = await client.PutAsJsonAsync(
                $"api/Supplier/{userId}/status",
                newStatus == "Active");

            if (!response.IsSuccessStatusCode)
            {
                throw new InvalidOperationException(
                    $"Supplier status update failed. HTTP Status: {(int)response.StatusCode}");
            }

            return new UserStatusUpdateResponseDto
            {
                PlatformUserId = userId,
                SourceService = "Supplier",
                NewStatus = newStatus,
                UpdatedAtUtc = DateTime.UtcNow
            };
        }

        // Update Agriculture Officer status
        if (source.Equals("Officer", StringComparison.OrdinalIgnoreCase) ||
            source.Equals("Agriculture Officer", StringComparison.OrdinalIgnoreCase))
        {
            if (newStatus == "Suspended")
            {
                throw new ArgumentException(
                    "Officer service supports only Active or Inactive status.");
            }

            var client = _httpClientFactory.CreateClient("OfficerService");

            var response = await client.PutAsJsonAsync(
                $"api/Officer/{userId}/status",
                newStatus == "Active");

            if (!response.IsSuccessStatusCode)
            {
                throw new InvalidOperationException(
                    $"Officer status update failed. HTTP Status: {(int)response.StatusCode}");
            }

            return new UserStatusUpdateResponseDto
            {
                PlatformUserId = userId,
                SourceService = "Officer",
                NewStatus = newStatus,
                UpdatedAtUtc = DateTime.UtcNow
            };
        }

        // Update Admin user's local status
        if (source.Equals("Admin", StringComparison.OrdinalIgnoreCase))
        {
            var user = await _context.UserAccounts
           .FirstOrDefaultAsync(u =>
            u.PlatformUserId == userId ||
            u.Id == userId);

            if (user == null)
            {
                throw new KeyNotFoundException(
                    "Admin user account not found.");
            }

            var previousStatus = user.Status;

            user.Status = newStatus;
            user.UpdatedAtUtc = DateTime.UtcNow;

            _context.UserStatusRecords.Add(new UserStatusRecord
            {
                PlatformUserId = user.PlatformUserId,
                PreviousStatus = previousStatus,
                NewStatus = newStatus,
                ChangedByAdminId = dto.ChangedByAdminId,
                Reason = dto.Reason,
                ChangedAtUtc = DateTime.UtcNow
            });

            _context.AuditLogs.Add(new AuditLog
            {
                AdminUserId = dto.ChangedByAdminId,
                Action = "User Status Updated",
                TargetType = "UserAccount",
                TargetId = user.Id,
                Description = dto.Reason,
                CreatedAtUtc = DateTime.UtcNow
            });

            await _context.SaveChangesAsync();

            return new UserStatusUpdateResponseDto
            {
                PlatformUserId = user.PlatformUserId,
                FullName = user.FullName,
                SourceService = "Admin",
                PreviousStatus = previousStatus,
                NewStatus = newStatus,
                UpdatedAtUtc = user.UpdatedAtUtc ?? DateTime.UtcNow
            };
        }

        throw new ArgumentException(
            "Invalid SourceService. Use Farmer, Supplier, Officer or Admin.");
    }

// 4. GET PLATFORM USERS FROM ALL SERVICES
public async Task<IReadOnlyList<PlatformUserDto>>
    GetPlatformUsersAsync()
{
    // Fetch each service independently.
    // If one service is unavailable, continue with the others.
    var farmers = await GetPlatformUsersFromServiceAsync(
        "FarmerService",
        "api/Farmer");

    var suppliers = await GetPlatformUsersFromServiceAsync(
        "SupplierService",
        "api/Supplier");

    var officers = await GetPlatformUsersFromServiceAsync(
        "OfficerService",
        "api/Officer");

    // Get Admin's own registered accounts
    var adminUsers = await _context.UserAccounts
        .AsNoTracking()
        .ToListAsync();

    var adminAccounts = adminUsers.Select(user =>
        new PlatformUserDto
        {
            PlatformUserId = user.PlatformUserId,
            FullName = user.FullName,
            Email = user.Email,
            Role = user.Role,
            Status = user.Status,
            SourceService = "Admin",
            CreatedAtUtc = user.CreatedAtUtc
        });

    // Combine users from all four services
    var allUsers = farmers
        .Concat(suppliers)
        .Concat(officers)
        .Concat(adminAccounts)
        .GroupBy(user => new
        {
            user.SourceService,
            user.PlatformUserId
        })
        .Select(group => group.First())
        .OrderBy(user => user.FullName)
        .ToList();

    return allUsers;
}

// Safely retrieve users from an individual service
private async Task<List<PlatformUserDto>>
    GetPlatformUsersFromServiceAsync(
        string clientName,
        string endpoint)
{
    var client = _httpClientFactory.CreateClient(clientName);

    try
    {
        var users =
            await client.GetFromJsonAsync<List<PlatformUserDto>>(
                endpoint);

        return users ?? new List<PlatformUserDto>();
    }
    catch (HttpRequestException)
    {
        return new List<PlatformUserDto>();
    }
    catch (TaskCanceledException)
    {
        return new List<PlatformUserDto>();
    }
    catch (JsonException)
    {
        return new List<PlatformUserDto>();
    }
}
       // 5. SERVICE HEALTH MONITORING
    public async Task<IReadOnlyList<ServiceHealthDto>>
        GetServiceHealthAsync()
    {
        var results = new List<ServiceHealthDto>();

        results.Add(await CheckServiceHealthAsync(
            "Farmer Service", "FarmerService"));

        results.Add(await CheckServiceHealthAsync(
            "Supplier Service", "SupplierService"));

        results.Add(await CheckServiceHealthAsync(
            "Officer Service", "OfficerService"));

        return results;
    }

    private async Task<ServiceHealthDto> CheckServiceHealthAsync(
        string serviceName,
        string clientName)
    {
        var client = _httpClientFactory.CreateClient(clientName);

        var result = new ServiceHealthDto
        {
            ServiceName = serviceName,
            ServiceUrl = client.BaseAddress?.ToString() ?? "",
            CheckedAtUtc = DateTime.UtcNow
        };

        try
        {
            using var response = await client.GetAsync("");

            result.HttpStatusCode = (int)response.StatusCode;

            result.Status = (int)response.StatusCode >= 500
                ? "Degraded"
                : "Online";

            if (result.Status == "Degraded")
                result.ErrorMessage =
                    "The service returned a server error.";
        }
        catch (HttpRequestException ex)
        {
            result.Status = "Unavailable";
            result.ErrorMessage = ex.Message;
        }
        catch (TaskCanceledException)
        {
            result.Status = "Unavailable";
            result.ErrorMessage = "The service request timed out.";
        }

        return result;
    }

    // 6. PLATFORM MONITORING
    public async Task<PlatformMonitoringDto>
        GetPlatformMonitoringAsync()
    {
        var services = await GetServiceHealthAsync();
        var activities = await GetRecentActivitiesAsync();

        return new PlatformMonitoringDto
        {
            GeneratedAtUtc = DateTime.UtcNow,

            FarmerServiceAvailable = services.Any(s =>
                s.ServiceName == "Farmer Service" &&
                s.Status == "Online"),

            SupplierServiceAvailable = services.Any(s =>
                s.ServiceName == "Supplier Service" &&
                s.Status == "Online"),

            OfficerServiceAvailable = services.Any(s =>
                s.ServiceName == "Officer Service" &&
                s.Status == "Online"),

            Services = services.ToList(),
            RecentActivities = activities.ToList()
        };
    }

    // 7. GET RECENT PLATFORM ACTIVITIES
    public async Task<IReadOnlyList<PlatformActivityDto>>
        GetRecentActivitiesAsync()
    {
        var activities = new List<PlatformActivityDto>();

        // Farmer Service: Supply Requests
        var supplyRequests = await GetRemoteArrayAsync(
            "FarmerService",
            "api/SupplyRequest/all");

        foreach (var item in supplyRequests)
        {
            activities.Add(new PlatformActivityDto
            {
                ActivityId = GetString(item, "id"),
                ActivityType = "Supply Request",
                Description =
                    $"Supply request: {GetString(item, "itemName")}",
                SourceService = "Farmer",
                Status = GetString(item, "status"),
                CreatedAtUtc = GetDate(item, "createdAtUtc")
            });
        }

        // Farmer Service: Crop Listings
        var cropListings = await GetRemoteArrayAsync(
            "FarmerService",
            "api/CropListing");

        foreach (var item in cropListings)
        {
            activities.Add(new PlatformActivityDto
            {
                ActivityId = GetString(item, "id"),
                ActivityType = "Crop Listing",
                Description =
                    $"Crop listing: {GetString(item, "cropName")}",
                SourceService = "Farmer",
                Status = "Listed",
                CreatedAtUtc = GetDate(item, "createdAtUtc")
            });
        }

        // Supplier Service: Submitted Quotations
        var quotations = await GetRemoteArrayAsync(
            "SupplierService",
            "api/Supplier/quotations/submitted");

        foreach (var item in quotations)
        {
            activities.Add(new PlatformActivityDto
            {
                ActivityId = GetString(item, "id"),
                ActivityType = "Quotation",
                Description =
                    $"Quotation for supply request: {GetString(item, "supplyRequestId")}",
                SourceService = "Supplier",
                Status = GetString(item, "status"),
                CreatedAtUtc = GetDate(item, "createdAtUtc")
            });
        }

        // Supplier Service: All Incoming Requests
        var incomingRequests = await GetRemoteArrayAsync(
            "SupplierService",
            "api/Supplier/admin/incoming-requests");

        foreach (var item in incomingRequests)
        {
            activities.Add(new PlatformActivityDto
            {
                ActivityId = GetString(item, "id"),
                ActivityType = "Incoming Supply Request",
                Description =
                    $"Incoming request: {GetString(item, "itemName")} from {GetString(item, "farmerName")}",
                SourceService = "Supplier",
                Status = GetString(item, "status"),
                CreatedAtUtc = GetDate(item, "receivedAtUtc")
            });
        }

        // Supplier Service: All Deliveries
        var deliveries = await GetRemoteArrayAsync(
            "SupplierService",
            "api/Supplier/admin/deliveries");

        foreach (var item in deliveries)
        {
            activities.Add(new PlatformActivityDto
            {
                ActivityId = GetString(item, "id"),
                ActivityType = "Delivery",
                Description =
                    $"Delivery tracking: {GetString(item, "trackingNumber")}",
                SourceService = "Supplier",
                Status = GetString(item, "status"),
                CreatedAtUtc = GetDate(item, "createdAtUtc")
            });
        }

        return activities
            .OrderByDescending(a => a.CreatedAtUtc)
            .Take(50)
            .ToList();
    }

   // 8. ADMIN DASHBOARD SUMMARY
public async Task<DashboardSummaryDto>
    GetDashboardSummaryAsync()
{
    // Get synchronized users from all services
    var users = await GetPlatformUsersAsync();

    var activities = await GetRecentActivitiesAsync();
    var services = await GetServiceHealthAsync();

    var farmerCount = users.Count(u =>
        u.Role.Equals(
            "Farmer",
            StringComparison.OrdinalIgnoreCase));

    var supplierCount = users.Count(u =>
        u.Role.Equals(
            "Supplier",
            StringComparison.OrdinalIgnoreCase));

    var officerCount = users.Count(u =>
        u.Role.Equals(
            "Officer",
            StringComparison.OrdinalIgnoreCase)
        ||
        u.Role.Equals(
            "Agriculture Officer",
            StringComparison.OrdinalIgnoreCase));

    var onlineCount = services.Count(s =>
        s.Status == "Online");

    return new DashboardSummaryDto
    {
        TotalFarmers = farmerCount,
        TotalSuppliers = supplierCount,
        TotalOfficers = officerCount,

        TotalPlatformUsers = users.Count,

        TotalSupplyRequests = activities.Count(a =>
            a.ActivityType == "Supply Request"),

        TotalQuotations = activities.Count(a =>
            a.ActivityType == "Quotation"),

        TotalOrders = 0,

        TotalDeliveries = activities.Count(a =>
            a.ActivityType == "Delivery"),

        TotalApprovals = 0,
        TotalRejections = 0,

        ActiveServices = onlineCount,
        UnavailableServices = services.Count - onlineCount,

        GeneratedAtUtc = DateTime.UtcNow
    };
}

    // 9. GET AUDIT LOGS
    public async Task<IReadOnlyList<AuditLog>>
        GetAuditLogsAsync()
    {
        return await _context.AuditLogs
            .AsNoTracking()
            .OrderByDescending(a => a.CreatedAtUtc)
            .ToListAsync();
    }

    // 10. ADMIN REPORT
    public async Task<AdminReportDto> GetAdminReportAsync()
    {
        var totalUsers = await _context.UserAccounts.CountAsync();

        var activeUsers = await _context.UserAccounts
            .CountAsync(u => u.Status == "Active");

        var inactiveUsers = await _context.UserAccounts
            .CountAsync(u => u.Status != "Active");

        return new AdminReportDto
        {
            TotalUsers = totalUsers,
            ActiveUsers = activeUsers,
            InactiveUsers = inactiveUsers,
            TotalTransactions = 0,
            GeneratedAtUtc = DateTime.UtcNow
        };
    }

    // 11. GET JSON ARRAY FROM ANOTHER SERVICE
    private async Task<List<JsonElement>> GetRemoteArrayAsync(
        string clientName,
        string endpoint)
    {
        var client = _httpClientFactory.CreateClient(clientName);

        try
        {
            using var response = await client.GetAsync(endpoint);

            if (!response.IsSuccessStatusCode)
                return new List<JsonElement>();

            await using var stream =
                await response.Content.ReadAsStreamAsync();

            using var document =
                await JsonDocument.ParseAsync(stream);

            if (document.RootElement.ValueKind !=
                JsonValueKind.Array)
                return new List<JsonElement>();

            return document.RootElement
                .EnumerateArray()
                .Select(item => item.Clone())
                .ToList();
        }
        catch (HttpRequestException)
        {
            return new List<JsonElement>();
        }
        catch (TaskCanceledException)
        {
            return new List<JsonElement>();
        }
        catch (JsonException)
        {
            return new List<JsonElement>();
        }
    }

    // 12. READ JSON STRING PROPERTY
    private static string GetString(
        JsonElement element,
        string propertyName)
    {
        foreach (var property in element.EnumerateObject())
        {
            if (property.Name.Equals(
                propertyName,
                StringComparison.OrdinalIgnoreCase))
            {
                return property.Value.ValueKind switch
                {
                    JsonValueKind.String =>
                        property.Value.GetString() ?? "",

                    JsonValueKind.Number =>
                        property.Value.ToString(),

                    JsonValueKind.True => "true",

                    JsonValueKind.False => "false",

                    _ => ""
                };
            }
        }

        return "";
    }

    // 13. READ JSON DATE PROPERTY
    private static DateTime? GetDate(
        JsonElement element,
        string propertyName)
    {
        var value = GetString(element, propertyName);

        if (DateTime.TryParse(value, out var date))
            return date;

        return null;
    }
}