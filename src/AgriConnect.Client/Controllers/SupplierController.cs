using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Json;
using System.Text.Json;
using AgriConnect.Client.Models;

namespace AgriConnect.Client.Controllers
{
    public class SupplierController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        private const string SupplierApiUrl = "http://localhost:5091";
        private const string SupplierSessionKey = "SupplierId";

        public SupplierController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        private HttpClient CreateClient()
        {
            return _httpClientFactory.CreateClient();
        }

        private Guid? GetCurrentSupplierId()
        {
            var value = HttpContext.Session.GetString(SupplierSessionKey);

            if (Guid.TryParse(value, out var supplierId))
                return supplierId;

            return null;
        }

        private IActionResult RequireSupplierProfile()
        {
            TempData["Message"] =
                "Please create your Supplier Profile first.";
            TempData["Success"] = false;

            return RedirectToAction(nameof(Profile));
        }

        private async Task SetApiErrorAsync(HttpResponseMessage response)
        {
            var details = await response.Content.ReadAsStringAsync();

            ViewBag.Message =
                $"Supplier API error: HTTP {(int)response.StatusCode}. {details}";

            ViewBag.Success = false;
        }

        // Supplier Dashboard
        [HttpGet]
        public IActionResult Index()
        {
            ViewBag.HasSupplierProfile =
                GetCurrentSupplierId().HasValue;

            return View();
        }

        // Supplier Profile - Display
        [HttpGet]
        public IActionResult Profile()
        {
            return View(new SupplierProfileViewModel());
        }


        // Supplier Profile - Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Profile(
            SupplierProfileViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            try
            {      // Check whether the supplier already exists by email
var emailUrl =
    $"{SupplierApiUrl}/api/Supplier/by-email?email={Uri.EscapeDataString(model.Email)}";

var emailResponse = await CreateClient().GetAsync(emailUrl);

if (emailResponse.IsSuccessStatusCode)
{
    var existingSupplier = await emailResponse.Content
        .ReadFromJsonAsync<SupplierProfileViewModel>();

    if (existingSupplier != null &&
        existingSupplier.Id != Guid.Empty)
    {
        HttpContext.Session.SetString(
            SupplierSessionKey,
            existingSupplier.Id.ToString());

        TempData["Message"] =
            "Existing supplier profile found. Welcome back!";

        TempData["Success"] = true;

        return RedirectToAction(nameof(Index));
    }
}
else if (emailResponse.StatusCode !=
         System.Net.HttpStatusCode.NotFound)
{
    await SetApiErrorAsync(emailResponse);
    return View(model);
}
                   var response = await CreateClient().PostAsJsonAsync(
                    $"{SupplierApiUrl}/api/Supplier",
                    model);

                if (response.IsSuccessStatusCode)
                {
                    var saved = await response.Content
                        .ReadFromJsonAsync<SupplierProfileViewModel>();

                    if (saved == null || saved.Id == Guid.Empty)
                    {
                        ViewBag.Message =
                            "Supplier was created, but the Supplier ID was not returned by the API.";

                        ViewBag.Success = false;
                        return View(model);
                    }

                    HttpContext.Session.SetString(
                        SupplierSessionKey,
                        saved.Id.ToString());

                    TempData["Message"] =
                        "Supplier profile created successfully!";

                    TempData["Success"] = true;

                    return RedirectToAction(nameof(Index));
                }

                await SetApiErrorAsync(response);
            }
            catch (HttpRequestException)
            {
                ViewBag.Message =
                    "Cannot connect to Supplier Service.";

                ViewBag.Success = false;
            }
            catch (JsonException)
            {
                ViewBag.Message =
                    "Unable to read Supplier Service response.";

                ViewBag.Success = false;
            }

            return View(model);
        }

        // Inventory - Display
        [HttpGet]
        public async Task<IActionResult> Inventory()
        {
            var supplierId = GetCurrentSupplierId();

            if (!supplierId.HasValue)
                return RequireSupplierProfile();

            var model = new SupplierInventoryPageViewModel
            {
                SupplierId = supplierId.Value.ToString()
            };

            await LoadInventoryAsync(model, supplierId.Value);

            return View(model);
        }

        // Add Inventory Item
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddInventory(
            SupplierInventoryPageViewModel model)
        {
            var supplierId = GetCurrentSupplierId();

            if (!supplierId.HasValue)
                return RequireSupplierProfile();

            model.SupplierId = supplierId.Value.ToString();

            if (!ModelState.IsValid)
            {
                await LoadInventoryAsync(model, supplierId.Value);
                return View("Inventory", model);
            }

            var data = new
            {
                SupplierId = supplierId.Value,
                model.ItemName,
                model.Description,
                model.QuantityAvailable,
                model.Unit,
                model.UnitPrice
            };

            try
            {
                var response = await CreateClient().PostAsJsonAsync(
                    $"{SupplierApiUrl}/api/Supplier/inventory",
                    data);

                if (response.IsSuccessStatusCode)
                {
                    TempData["Message"] =
                        "Inventory item added successfully!";

                    TempData["Success"] = true;

                    return RedirectToAction(nameof(Inventory));
                }

                await SetApiErrorAsync(response);
            }
            catch (HttpRequestException)
            {
                ViewBag.Message =
                    "Cannot connect to Supplier Service.";

                ViewBag.Success = false;
            }

            await LoadInventoryAsync(model, supplierId.Value);

            return View("Inventory", model);
        }

        private async Task LoadInventoryAsync(
            SupplierInventoryPageViewModel model,
            Guid supplierId)
        {
            try
            {
                var items = await CreateClient()
                    .GetFromJsonAsync<List<SupplierInventoryItemViewModel>>(
                        $"{SupplierApiUrl}/api/Supplier/{supplierId}/inventory");

                model.Items = items ?? new();
            }
            catch (HttpRequestException)
            {
                ViewBag.Message =
                    "Cannot retrieve inventory from Supplier Service.";

                ViewBag.Success = false;
            }
            catch (JsonException)
            {
                ViewBag.Message =
                    "Unable to read inventory data.";

                ViewBag.Success = false;
            }
        }

        // Incoming Supply Requests
        [HttpGet]
        public async Task<IActionResult> SupplyRequests()
        {
            var supplierId = GetCurrentSupplierId();

            if (!supplierId.HasValue)
                return RequireSupplierProfile();

            ViewBag.SupplierId = supplierId.Value.ToString();

            try
            {
                var requests = await CreateClient()
                    .GetFromJsonAsync<List<SupplierIncomingRequestViewModel>>(
                        $"{SupplierApiUrl}/api/Supplier/{supplierId.Value}/incoming-requests");

                return View(requests ?? new());
            }
            catch (HttpRequestException)
            {
                ViewBag.Message =
                    "Cannot connect to Supplier Service.";
            }
            catch (JsonException)
            {
                ViewBag.Message =
                    "Unable to read incoming requests.";
            }

            return View(new List<SupplierIncomingRequestViewModel>());
        }

        // Quotations - Display
        [HttpGet]
        public async Task<IActionResult> Quotations()
        {
            var supplierId = GetCurrentSupplierId();

            if (!supplierId.HasValue)
                return RequireSupplierProfile();

            var model = new SupplierQuotationPageViewModel
            {
                SupplierId = supplierId.Value.ToString()
            };

            await LoadQuotationsAsync(model, supplierId.Value);

            return View(model);
        }

        // Create Quotation
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateQuotation(
            SupplierQuotationPageViewModel model)
        {
            var supplierId = GetCurrentSupplierId();

            if (!supplierId.HasValue)
                return RequireSupplierProfile();

            model.SupplierId = supplierId.Value.ToString();

            if (!Guid.TryParse(
                    model.SupplyRequestId,
                    out var supplyRequestId))
            {
                ModelState.AddModelError(
                    nameof(model.SupplyRequestId),
                    "Enter a valid Supply Request ID.");
            }

            if (!ModelState.IsValid)
            {
                await LoadQuotationsAsync(model, supplierId.Value);
                return View("Quotations", model);
            }

            var data = new
            {
                SupplierId = supplierId.Value,
                SupplyRequestId = supplyRequestId,
                model.UnitPrice,
                model.AvailableQuantity,
                model.Unit,
                model.EstimatedDeliveryDate,
                model.ValidUntilUtc,
                model.Notes
            };

            try
            {
                var response = await CreateClient().PostAsJsonAsync(
                    $"{SupplierApiUrl}/api/Supplier/quotations",
                    data);

                if (response.IsSuccessStatusCode)
                {
                    TempData["Message"] =
                        "Quotation submitted successfully!";

                    TempData["Success"] = true;

                    return RedirectToAction(nameof(Quotations));
                }

                await SetApiErrorAsync(response);
            }
            catch (HttpRequestException)
            {
                ViewBag.Message =
                    "Cannot connect to Supplier Service.";

                ViewBag.Success = false;
            }

            await LoadQuotationsAsync(model, supplierId.Value);

            return View("Quotations", model);
        }

        private async Task LoadQuotationsAsync(
            SupplierQuotationPageViewModel model,
            Guid supplierId)
        {
            try
            {
                model.Quotations = await CreateClient()
                    .GetFromJsonAsync<List<SupplierQuotationItemViewModel>>(
                        $"{SupplierApiUrl}/api/Supplier/{supplierId}/quotations")
                    ?? new();
            }
            catch (HttpRequestException)
            {
                ViewBag.Message =
                    "Cannot retrieve quotations.";
            }
            catch (JsonException)
            {
                ViewBag.Message =
                    "Unable to read quotation data.";
            }
        }

        // Deliveries - Display
        [HttpGet]
        public async Task<IActionResult> Deliveries()
        {
            var supplierId = GetCurrentSupplierId();

            if (!supplierId.HasValue)
                return RequireSupplierProfile();

            var model = new SupplierDeliveryPageViewModel
            {
                SupplierId = supplierId.Value.ToString()
            };

            await LoadDeliveriesAsync(model, supplierId.Value);

            return View(model);
        }

        // Create Delivery
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateDelivery(
            SupplierDeliveryPageViewModel model)
        {
            var supplierId = GetCurrentSupplierId();

            if (!supplierId.HasValue)
                return RequireSupplierProfile();

            model.SupplierId = supplierId.Value.ToString();

            if (!Guid.TryParse(
                    model.QuotationId,
                    out var quotationId))
            {
                ModelState.AddModelError(
                    nameof(model.QuotationId),
                    "Enter a valid Quotation ID.");
            }

            if (!Guid.TryParse(
                    model.SupplyRequestId,
                    out var supplyRequestId))
            {
                ModelState.AddModelError(
                    nameof(model.SupplyRequestId),
                    "Enter a valid Supply Request ID.");
            }

            if (!ModelState.IsValid)
            {
                await LoadDeliveriesAsync(model, supplierId.Value);
                return View("Deliveries", model);
            }

            var data = new
            {
                SupplierId = supplierId.Value,
                QuotationId = quotationId,
                SupplyRequestId = supplyRequestId,
                model.DeliveryAddress
            };

            try
            {
                var response = await CreateClient().PostAsJsonAsync(
                    $"{SupplierApiUrl}/api/Supplier/deliveries",
                    data);

                if (response.IsSuccessStatusCode)
                {
                    TempData["Message"] =
                        "Delivery created successfully!";

                    TempData["Success"] = true;

                    return RedirectToAction(nameof(Deliveries));
                }

                await SetApiErrorAsync(response);
            }
            catch (HttpRequestException)
            {
                ViewBag.Message =
                    "Cannot connect to Supplier Service.";

                ViewBag.Success = false;
            }

            await LoadDeliveriesAsync(model, supplierId.Value);

            return View("Deliveries", model);
        }

        // Update Delivery Status
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateDeliveryStatus(
            Guid deliveryId,
            string status,
            string? trackingNumber)
        {
            var supplierId = GetCurrentSupplierId();

            if (!supplierId.HasValue)
                return RequireSupplierProfile();

            if (deliveryId == Guid.Empty ||
                string.IsNullOrWhiteSpace(status))
            {
                TempData["Message"] =
                    "Delivery ID and status are required.";

                TempData["Success"] = false;

                return RedirectToAction(nameof(Deliveries));
            }

            var data = new
            {
                Status = status,
                TrackingNumber = trackingNumber ?? string.Empty
            };

            try
            {
                var response = await CreateClient().PutAsJsonAsync(
                    $"{SupplierApiUrl}/api/Supplier/deliveries/{deliveryId}/status",
                    data);

                if (response.IsSuccessStatusCode)
                {
                    TempData["Message"] =
                        "Delivery status updated successfully!";

                    TempData["Success"] = true;
                }
                else
                {
                    TempData["Message"] =
                        $"Unable to update delivery. HTTP {(int)response.StatusCode}.";

                    TempData["Success"] = false;
                }
            }
            catch (HttpRequestException)
            {
                TempData["Message"] =
                    "Cannot connect to Supplier Service.";

                TempData["Success"] = false;
            }

            return RedirectToAction(nameof(Deliveries));
        }

        private async Task LoadDeliveriesAsync(
            SupplierDeliveryPageViewModel model,
            Guid supplierId)
        {
            try
            {
                model.Deliveries = await CreateClient()
                    .GetFromJsonAsync<List<SupplierDeliveryItemViewModel>>(
                        $"{SupplierApiUrl}/api/Supplier/{supplierId}/deliveries")
                    ?? new();
            }
            catch (HttpRequestException)
            {
                ViewBag.Message =
                    "Cannot retrieve delivery records.";
            }
            catch (JsonException)
            {
                ViewBag.Message =
                    "Unable to read delivery data.";
            }
        }
    }
}