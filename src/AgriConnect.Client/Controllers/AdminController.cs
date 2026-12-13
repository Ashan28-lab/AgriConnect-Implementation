using System.Text.Json;
using Microsoft.AspNetCore.Mvc;

namespace AgriConnect.Client.Controllers
{
    public class AdminController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public AdminController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public IActionResult Index() => View();

        public IActionResult UserAccounts() => View();

        public IActionResult UserStatus() => View();

       public async Task<IActionResult> AuditLogs()
{
    ViewBag.AuditLogs = new List<JsonElement>();
    ViewBag.AuditError = null;

    try
    {
        var client = _httpClientFactory.CreateClient();

        var response = await client.GetAsync(
            "http://localhost:5249/api/Admin/audit-logs");

        if (!response.IsSuccessStatusCode)
        {
            ViewBag.AuditError =
                $"Admin API returned HTTP {(int)response.StatusCode}.";

            return View();
        }

        using var document = JsonDocument.Parse(
            await response.Content.ReadAsStringAsync());

        if (document.RootElement.ValueKind == JsonValueKind.Array)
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

        public async Task<IActionResult> Reports()
        {
            ViewBag.TotalUsers = 0;
            ViewBag.ActiveUsers = 0;
            ViewBag.InactiveUsers = 0;
            ViewBag.ReportError = null;

            try
            {
                var client = _httpClientFactory.CreateClient();

                var response = await client.GetAsync(
                    "http://localhost:5249/api/Admin/report");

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