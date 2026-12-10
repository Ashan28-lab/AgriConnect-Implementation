using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Json;
using System.Text.Json;
using AgriConnect.Client.Models;

namespace AgriConnect.Client.Controllers
{
    public class FarmerController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        private const string FarmerApiUrl = "http://localhost:5021";
        private const string OfficerApiUrl = "http://localhost:5032";

        public FarmerController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        // 1. Farmer Dashboard
        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        // 2. Farmer Profile - Display
        [HttpGet]
        public IActionResult Profile()
        {
            return View(new FarmerProfileViewModel());
        }

        // 3. Farmer Profile - Save
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Profile(
            FarmerProfileViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            try
            {
                var client = _httpClientFactory.CreateClient();

                var response = await client.PostAsJsonAsync(
                    $"{FarmerApiUrl}/api/Farmer", model);

                if (response.IsSuccessStatusCode)
                {
                    ViewBag.Message =
                        "Farmer profile created successfully!";

                    ViewBag.Success = true;

                    return View(new FarmerProfileViewModel());
                }

                ViewBag.Message = response.StatusCode ==
                    System.Net.HttpStatusCode.Conflict
                    ? "A farmer with this email already exists."
                    : "Unable to save the profile. Please try again.";

                ViewBag.Success = false;
            }
            catch (HttpRequestException)
            {
                ViewBag.Message =
                    "Cannot connect to Farmer Service.";

                ViewBag.Success = false;
            }

            return View(model);
        }

        // 4. Farmer Supply Requests - Display
        [HttpGet]
        public async Task<IActionResult> SupplyRequests(
            string? farmerId)
        {
            var model = new SupplyRequestPageViewModel
            {
                FarmerId = farmerId ?? string.Empty,
                PreferredDeliveryDate = DateTime.Today
            };

            if (Guid.TryParse(farmerId, out var id))
            {
                try
                {
                    var client = _httpClientFactory.CreateClient();

                    var requests =
                        await client.GetFromJsonAsync<
                            List<SupplyRequestItemViewModel>>(
                            $"{FarmerApiUrl}/api/SupplyRequest/{id}");

                    model.Requests = requests ??
                        new List<SupplyRequestItemViewModel>();
                }
                catch (HttpRequestException)
                {
                    ViewBag.Message =
                        "Cannot connect to Farmer Service.";

                    ViewBag.Success = false;
                }
                catch (JsonException)
                {
                    ViewBag.Message =
                        "Unable to read supply request data.";

                    ViewBag.Success = false;
                }
            }

            return View(model);
        }

        // 5. Create a new Supply Request
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateSupplyRequest(
            SupplyRequestPageViewModel model)
        {
            if (!Guid.TryParse(model.FarmerId, out var farmerId))
            {
                ModelState.AddModelError(
                    "FarmerId",
                    "Enter a valid Farmer ID.");
            }

            if (!ModelState.IsValid)
                return View("SupplyRequests", model);

            try
            {
                var client = _httpClientFactory.CreateClient();

                var requestData = new
                {
                    FarmerId = farmerId,
                    model.ItemName,
                    model.Quantity,
                    model.Unit,
                    model.DeliveryLocation,
                    model.PreferredDeliveryDate
                };

                var response = await client.PostAsJsonAsync(
                    $"{FarmerApiUrl}/api/SupplyRequest",
                    requestData);

                if (response.IsSuccessStatusCode)
                {
                    TempData["Message"] =
                        "Supply request created successfully!";

                    TempData["Success"] = true;

                    return RedirectToAction(
                        "SupplyRequests",
                        new { farmerId = farmerId });
                }

                if (response.StatusCode ==
                    System.Net.HttpStatusCode.NotFound)
                {
                    ModelState.AddModelError(
                        "FarmerId",
                        "Farmer not found. Check the Farmer ID.");
                }
                else
                {
                    ModelState.AddModelError(
                        "",
                        "Unable to create supply request.");
                }

                return View("SupplyRequests", model);
            }
            catch (HttpRequestException)
            {
                ModelState.AddModelError(
                    "",
                    "Cannot connect to Farmer Service.");

                return View("SupplyRequests", model);
            }
        }

        // 6. Crop Listings - Display existing listings
        [HttpGet]
        public async Task<IActionResult> CropListings(
            string? farmerId)
        {
            var model = new FarmerCropListingViewModel
            {
                FarmerId = farmerId ?? string.Empty,
                HarvestDate = DateTime.Today
            };

            if (Guid.TryParse(farmerId, out var id))
            {
                try
                {
                    var client = _httpClientFactory.CreateClient();

                    var listings =
                        await client.GetFromJsonAsync<
                            List<FarmerCropListingItemViewModel>>(
                            $"{FarmerApiUrl}/api/CropListing/farmer/{id}");

                    model.Listings = listings ??
                        new List<FarmerCropListingItemViewModel>();
                }
                catch (HttpRequestException)
                {
                    ViewBag.Message =
                        "Cannot connect to Farmer Service.";

                    ViewBag.Success = false;
                }
                catch (JsonException)
                {
                    ViewBag.Message =
                        "Unable to read crop listing data.";

                    ViewBag.Success = false;
                }
            }

            return View(model);
        }

        // 7. Create a new Crop Listing
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateCropListing(
            FarmerCropListingViewModel model)
        {
            if (!Guid.TryParse(model.FarmerId, out var farmerId))
            {
                ModelState.AddModelError(
                    nameof(model.FarmerId),
                    "Enter a valid Farmer ID.");
            }

            if (!ModelState.IsValid)
                return View("CropListings", model);

            try
            {
                var client = _httpClientFactory.CreateClient();

                var cropData = new
                {
                    FarmerId = farmerId,
                    model.CropName,
                    model.Description,
                    model.QuantityAvailable,
                    model.Unit,
                    model.PricePerUnit,
                    model.Location,
                    model.HarvestDate
                };

                var response = await client.PostAsJsonAsync(
                    $"{FarmerApiUrl}/api/CropListing",
                    cropData);

                if (response.IsSuccessStatusCode)
                {
                    TempData["Message"] =
                        "Crop listing created successfully!";

                    TempData["Success"] = true;

                    return RedirectToAction(
                        "CropListings",
                        new { farmerId = farmerId });
                }

                if (response.StatusCode ==
                    System.Net.HttpStatusCode.NotFound)
                {
                    ModelState.AddModelError(
                        nameof(model.FarmerId),
                        "Farmer not found. Check the Farmer ID.");
                }
                else
                {
                    var errorDetails =
                        await response.Content.ReadAsStringAsync();

                    ModelState.AddModelError(
                        "",
                        $"Unable to create crop listing. HTTP {(int)response.StatusCode}. {errorDetails}");
                }

                ViewBag.Success = false;
            }
            catch (HttpRequestException)
            {
                ViewBag.Message =
                    "Cannot connect to Farmer Service.";

                ViewBag.Success = false;
            }

            return View("CropListings", model);
        }

        // 8. Farmer Orders - Display
        [HttpGet]
        public async Task<IActionResult> Orders(string? farmerId)
        {
            var model = new FarmerOrderPageViewModel
            {
                FarmerId = farmerId ?? string.Empty
            };

            if (string.IsNullOrWhiteSpace(farmerId))
            {
                ViewBag.Message =
                    "Enter your Farmer ID to view your orders.";

                return View(model);
            }

            if (!Guid.TryParse(farmerId, out _))
            {
                ViewBag.Message = "Enter a valid Farmer ID.";
                ViewBag.Success = false;

                return View(model);
            }

            await LoadFarmerOrdersAsync(model);

            return View(model);
        }

        // 9. Create a new Farmer Order
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateOrder(
            FarmerOrderPageViewModel model)
        {
            if (!Guid.TryParse(model.FarmerId, out var farmerId))
            {
                ModelState.AddModelError(
                    nameof(model.FarmerId),
                    "Enter a valid Farmer ID.");
            }

            if (!Guid.TryParse(model.SupplyRequestId, out var supplyRequestId))
            {
                ModelState.AddModelError(
                    nameof(model.SupplyRequestId),
                    "Enter a valid Supply Request ID.");
            }

            if (!Guid.TryParse(
                model.SelectedQuotationId, out var quotationId))
            {
                ModelState.AddModelError(
                    nameof(model.SelectedQuotationId),
                    "Enter a valid Quotation ID.");
            }

            if (!ModelState.IsValid)
            {
                await LoadFarmerOrdersAsync(model);
                return View("Orders", model);
            }

            try
            {
                var client = _httpClientFactory.CreateClient();

                var orderData = new
                {
                    FarmerId = farmerId,
                    SupplyRequestId = supplyRequestId,
                    SelectedQuotationId = quotationId,
                    model.Quantity,
                    model.Unit,
                    model.DeliveryLocation
                };

                var response = await client.PostAsJsonAsync(
                    $"{FarmerApiUrl}/api/Order",
                    orderData);

                if (response.IsSuccessStatusCode)
                {
                    TempData["Message"] =
                        "Order created successfully!";

                    TempData["Success"] = true;

                    return RedirectToAction(
                        "Orders",
                        new { farmerId = model.FarmerId });
                }

                var errorDetails =
                    await response.Content.ReadAsStringAsync();

                ViewBag.Message =
                    $"Unable to create order. HTTP {(int)response.StatusCode}. {errorDetails}";

                ViewBag.Success = false;
            }
            catch (HttpRequestException)
            {
                ViewBag.Message =
                    "Cannot connect to Farmer Service.";

                ViewBag.Success = false;
            }

            await LoadFarmerOrdersAsync(model);

            return View("Orders", model);
        }

        // Load orders from Farmer Service
        private async Task LoadFarmerOrdersAsync(
            FarmerOrderPageViewModel model)
        {
            if (!Guid.TryParse(model.FarmerId, out var farmerId))
                return;

            try
            {
                var client = _httpClientFactory.CreateClient();

                var orders =
                    await client.GetFromJsonAsync<
                        List<FarmerOrderItemViewModel>>(
                        $"{FarmerApiUrl}/api/Order/farmer/{farmerId}");

                model.Orders = orders ??
                    new List<FarmerOrderItemViewModel>();

                ViewBag.Success = true;

                if (model.Orders.Count == 0)
                {
                    ViewBag.Message =
                        "No orders found for this farmer yet.";
                }
            }
            catch (HttpRequestException)
            {
                ViewBag.Message =
                    "Cannot connect to Farmer Service.";

                ViewBag.Success = false;
            }
            catch (JsonException)
            {
                ViewBag.Message =
                    "Unable to read order data.";

                ViewBag.Success = false;
            }
        }

        // 10. Farmer Recommendations - Get from Officer Service
        [HttpGet]
        public async Task<IActionResult> Recommendations(
            string? farmerId)
        {
            var model = new FarmerRecommendationsPageViewModel
            {
                FarmerId = farmerId ?? string.Empty
            };

            if (string.IsNullOrWhiteSpace(farmerId))
            {
                ViewBag.Message =
                    "Enter your Farmer ID to view recommendations.";

                return View(model);
            }

            if (!Guid.TryParse(farmerId, out var id))
            {
                ViewBag.Message =
                    "Enter a valid Farmer ID.";

                ViewBag.Success = false;

                return View(model);
            }

            try
            {
                var client = _httpClientFactory.CreateClient();

                var recommendations =
                    await client.GetFromJsonAsync<
                        List<FarmerRecommendationItemViewModel>>(
                        $"{OfficerApiUrl}/api/Officer/farmer/{id}/recommendations");

                model.Recommendations = recommendations ??
                    new List<FarmerRecommendationItemViewModel>();

                ViewBag.Success = true;

                if (model.Recommendations.Count == 0)
                {
                    ViewBag.Message =
                        "No recommendations available for this farmer yet.";
                }
            }
            catch (HttpRequestException)
            {
                ViewBag.Message =
                    "Cannot connect to Officer Service.";

                ViewBag.Success = false;
            }
            catch (JsonException)
            {
                ViewBag.Message =
                    "Unable to read recommendation data.";

                ViewBag.Success = false;
            }

            return View(model);
        }
    }
}