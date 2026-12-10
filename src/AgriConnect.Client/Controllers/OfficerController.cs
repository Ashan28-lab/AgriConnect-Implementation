
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Net.Http.Json;
using System.Text.Json;
using AgriConnect.Client.Models;

namespace AgriConnect.Client.Controllers
{
    public class OfficerController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        private const string OfficerApiUrl = "http://localhost:5032";
        private const string FarmerApiUrl = "http://localhost:5021";

        public OfficerController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        // 1. Officer Dashboard
        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        // 2. Officer Profile - Display
        [HttpGet]
        public IActionResult Profile()
        {
            return View(new OfficerProfileViewModel());
        }

        // 3. Officer Profile - Save
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Profile(
            OfficerProfileViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            try
            {
                var client = _httpClientFactory.CreateClient();

                var response = await client.PostAsJsonAsync(
                    $"{OfficerApiUrl}/api/Officer",
                    model);

                if (response.IsSuccessStatusCode)
                {
                    ViewBag.Message =
                        "Officer profile created successfully!";

                    ViewBag.Success = true;

                    return View(new OfficerProfileViewModel());
                }

                var errorDetails =
                    await response.Content.ReadAsStringAsync();

                ViewBag.Message =
                    $"Unable to create Officer profile. HTTP {(int)response.StatusCode}. {errorDetails}";

                ViewBag.Success = false;
            }
            catch (HttpRequestException)
            {
                ViewBag.Message =
                    "Cannot connect to Officer Service.";

                ViewBag.Success = false;
            }

            return View(model);
        }

        // 4. Farmer Supply Requests - Get All Requests
        [HttpGet]
        public async Task<IActionResult> SupplyRequests()
        {
            try
            {
                var client = _httpClientFactory.CreateClient();

                var requests =
                    await client.GetFromJsonAsync<
                        List<OfficerSupplyRequestViewModel>>(
                            $"{FarmerApiUrl}/api/SupplyRequest/all");

                return View(
                    requests ??
                    new List<OfficerSupplyRequestViewModel>());
            }
            catch (HttpRequestException)
            {
                ViewBag.Error =
                    "Cannot connect to Farmer Service. Please check whether it is running.";

                return View(
                    new List<OfficerSupplyRequestViewModel>());
            }
            catch (JsonException)
            {
                ViewBag.Error =
                    "Unable to read supply request data.";

                return View(
                    new List<OfficerSupplyRequestViewModel>());
            }
        }

        // 5. Officer Reviews - Display
        [HttpGet]
        public IActionResult Reviews()
        {
            return View(new OfficerReviewViewModel());
        }

        // 6. Officer Reviews - Submit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Reviews(
            OfficerReviewViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            if (!Guid.TryParse(
                model.SupplyRequestId,
                out Guid supplyRequestId))
            {
                ModelState.AddModelError(
                    nameof(model.SupplyRequestId),
                    "Enter a valid Supply Request ID.");

                return View(model);
            }

            if (!Guid.TryParse(
                model.OfficerId,
                out Guid officerId))
            {
                ModelState.AddModelError(
                    nameof(model.OfficerId),
                    "Enter a valid Officer ID.");

                return View(model);
            }

            var reviewData = new
            {
                SupplyRequestId = supplyRequestId,
                OfficerId = officerId,
                ComplianceStatus = model.ComplianceStatus,
                Decision = model.Decision,
                ReviewNotes = model.ReviewNotes
            };

            try
            {
                var client = _httpClientFactory.CreateClient();

                var response = await client.PostAsJsonAsync(
                    $"{OfficerApiUrl}/api/Officer/review",
                    reviewData);

                if (response.IsSuccessStatusCode)
                {
                    ViewBag.Message =
                        "Request review submitted successfully!";

                    ViewBag.Success = true;

                    return View(new OfficerReviewViewModel());
                }

                var errorDetails =
                    await response.Content.ReadAsStringAsync();

                ViewBag.Message =
                    $"Review submission failed. HTTP {(int)response.StatusCode}. {errorDetails}";

                ViewBag.Success = false;
            }
            catch (HttpRequestException)
            {
                ViewBag.Message =
                    "Cannot connect to Officer Service.";

                ViewBag.Success = false;
            }

            return View(model);
        }

        // 7. Officer Recommendations - Display
        [HttpGet]
        public IActionResult Recommendations()
        {
            return View(new OfficerRecommendationViewModel());
        }

        // 8. Officer Recommendations - Submit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Recommendations(
            OfficerRecommendationViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            if (!Guid.TryParse(
                model.OfficerId,
                out Guid officerId))
            {
                ModelState.AddModelError(
                    nameof(model.OfficerId),
                    "Enter a valid Officer ID.");

                return View(model);
            }

            if (!Guid.TryParse(
                model.FarmerId,
                out Guid farmerId))
            {
                ModelState.AddModelError(
                    nameof(model.FarmerId),
                    "Enter a valid Farmer ID.");

                return View(model);
            }

            var recommendationData = new
            {
                OfficerId = officerId,
                FarmerId = farmerId,
                Title = model.Title,
                Message = model.Message,
                Category = model.Category
            };

            try
            {
                var client = _httpClientFactory.CreateClient();

                var response = await client.PostAsJsonAsync(
                    $"{OfficerApiUrl}/api/Officer/recommendation",
                    recommendationData);

                if (response.IsSuccessStatusCode)
                {
                    ViewBag.Message =
                        "Recommendation submitted successfully!";

                    ViewBag.Success = true;

                    return View(
                        new OfficerRecommendationViewModel());
                }

                var errorDetails =
                    await response.Content.ReadAsStringAsync();

                ViewBag.Message =
                    $"Recommendation failed. HTTP {(int)response.StatusCode}. {errorDetails}";

                ViewBag.Success = false;
            }
            catch (HttpRequestException)
            {
                ViewBag.Message =
                    "Cannot connect to Officer Service.";

                ViewBag.Success = false;
            }

            return View(model);
        }
    }
}
