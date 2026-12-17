using System.Net.Http.Json;
using System.Net.Http.Headers;
using System.Text.Json;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;

namespace AgriConnect.Client.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly ILogger<AdminController> _logger;

       private const string AdminApiUrl =
       "http://localhost:5249/";

       public AdminController(
      IHttpClientFactory httpClientFactory,
      ILogger<AdminController> logger)
    {
    _httpClientFactory = httpClientFactory;
    _logger = logger;
    }
        // Create an authenticated Admin API client
        private async Task<HttpClient> CreateAdminApiClientAsync()
        {
            var token = await HttpContext.GetTokenAsync(
                "access_token");
            _logger.LogInformation(
           "Admin JWT token available: {TokenAvailable}",
            !string.IsNullOrWhiteSpace(token));
            if (string.IsNullOrWhiteSpace(token))
            {
                throw new UnauthorizedAccessException(
                    "Admin authentication token is missing.");
            }

            var client = _httpClientFactory.CreateClient();

            client.BaseAddress = new Uri(AdminApiUrl);

            client.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", token);

            return client;
        }

        public IActionResult Index()
        {
            return View();
        }
        [HttpGet]
public async Task<IActionResult> DashboardData()
{
    try
    {
        using var client = await CreateAdminApiClientAsync();

        var response = await client.GetAsync(
            "api/Admin/dashboard");

        var content = await response.Content.ReadAsStringAsync();

        return new ContentResult
        {
            Content = content,
            ContentType = "application/json",
            StatusCode = (int)response.StatusCode
        };
    }
    catch (Exception ex)
    {
        _logger.LogError(ex, "Dashboard data request failed.");

        return StatusCode(502, new
        {
            message = "Unable to retrieve dashboard data."
        });
    }
}

[HttpGet]
public async Task<IActionResult> ServiceHealthData()
{
    try
    {
        using var client = await CreateAdminApiClientAsync();

        var response = await client.GetAsync(
            "api/Admin/service-health");

        var content = await response.Content.ReadAsStringAsync();

        return new ContentResult
        {
            Content = content,
            ContentType = "application/json",
            StatusCode = (int)response.StatusCode
        };
    }
    catch (Exception ex)
    {
        _logger.LogError(ex, "Service health request failed.");

        return StatusCode(502, new
        {
            message = "Unable to retrieve service health."
        });
    }
}

[HttpGet]
public async Task<IActionResult> ActivitiesData()
{
    try
    {
        using var client = await CreateAdminApiClientAsync();

        var response = await client.GetAsync(
            "api/Admin/activities");

        var content = await response.Content.ReadAsStringAsync();

        return new ContentResult
        {
            Content = content,
            ContentType = "application/json",
            StatusCode = (int)response.StatusCode
        };
    }
    catch (Exception ex)
    {
        _logger.LogError(ex, "Activities request failed.");

        return StatusCode(502, new
        {
            message = "Unable to retrieve activities."
        });
    }
}
        public IActionResult UserAccounts()
        {
            return View();
        }

        public IActionResult UserStatus()
        {
            return View();
        }

        // GET PLATFORM USERS THROUGH SECURE SERVER-SIDE PROXY
[HttpGet]
public async Task<IActionResult> PlatformUsers()
{
    try
    {
        using var client = await CreateAdminApiClientAsync();

        var response = await client.GetAsync(
            "api/Admin/platform-users");

        var content = await response.Content.ReadAsStringAsync();

        return new ContentResult
        {
            Content = content,
            ContentType = "application/json",
            StatusCode = (int)response.StatusCode
        };
    }
    catch (Exception ex)
    {
        return StatusCode(502, new
        {
            message = "Unable to retrieve platform users.",
            detail = ex.Message
        });
    }
}

[HttpPut]
[ValidateAntiForgeryToken]
public async Task<IActionResult> UpdateUserStatus(
    Guid userId,
    [FromBody] JsonElement update)
{
    try
    {
        using var client = await CreateAdminApiClientAsync();

        var response = await client.PutAsJsonAsync(
            $"api/Admin/users/{userId}/status",
            update);

        var content = await response.Content.ReadAsStringAsync();

        return new ContentResult
        {
            Content = content,
            ContentType = "application/json",
            StatusCode = (int)response.StatusCode
        };
    }
    catch (Exception ex)
    {
        _logger.LogError(ex, "User status update failed.");

        return StatusCode(502, new
        {
            message = "Unable to update user status."
        });
    }
}

// CREATE USER THROUGH SECURE SERVER-SIDE PROXY
[HttpPost]
[ValidateAntiForgeryToken]
public async Task<IActionResult> CreateUser(
    [FromBody] JsonElement account)
{
    try
    {
        using var client = await CreateAdminApiClientAsync();

        var response = await client.PostAsJsonAsync(
            "api/Admin/users",
            account);

        var content = await response.Content.ReadAsStringAsync();

        return new ContentResult
        {
            Content = content,
            ContentType = "application/json",
            StatusCode = (int)response.StatusCode
        };
    }
    catch (Exception ex)
    {
        return StatusCode(502, new
        {
            message = "Unable to create user account.",
            detail = ex.Message
        });
    }
}

        // AUDIT LOGS
        public async Task<IActionResult> AuditLogs()
        {
            ViewBag.AuditLogs = new List<JsonElement>();
            ViewBag.AuditError = null;

            try
            {
                using var client =
                    await CreateAdminApiClientAsync();

                var response = await client.GetAsync(
                    "api/Admin/audit-logs");

                if (!response.IsSuccessStatusCode)
                {
                    ViewBag.AuditError =
                        $"Admin API returned HTTP {(int)response.StatusCode}.";

                    return View();
                }

                using var document = JsonDocument.Parse(
                    await response.Content.ReadAsStringAsync());

                if (document.RootElement.ValueKind ==
                    JsonValueKind.Array)
                {
                    ViewBag.AuditLogs = document.RootElement
                        .EnumerateArray()
                        .Select(item => item.Clone())
                        .ToList();
                }
            }
            catch (Exception ex)
            {
                ViewBag.AuditError = ex.Message;
            }

            return View();
        }

        // REPORTS
        public async Task<IActionResult> Reports()
        {
            ViewBag.TotalUsers = 0;
            ViewBag.ActiveUsers = 0;
            ViewBag.InactiveUsers = 0;
            ViewBag.ReportError = null;

            try
            {
                using var client =
                    await CreateAdminApiClientAsync();

                var response = await client.GetAsync(
                    "api/Admin/report");

                if (!response.IsSuccessStatusCode)
                {
                    ViewBag.ReportError =
                        $"Admin API returned HTTP {(int)response.StatusCode}.";

                    return View();
                }

                using var document = JsonDocument.Parse(
                    await response.Content.ReadAsStringAsync());

                var root = document.RootElement;

                ViewBag.TotalUsers =
                    root.GetProperty("totalUsers").GetInt32();

                ViewBag.ActiveUsers =
                    root.GetProperty("activeUsers").GetInt32();

                ViewBag.InactiveUsers =
                    root.GetProperty("inactiveUsers").GetInt32();
            }
            catch (Exception ex)
            {
                ViewBag.ReportError = ex.Message;
            }

            return View();
        }
    }
}