
using Microsoft.AspNetCore.Mvc;

namespace AgriConnect.Client.Controllers
{
    public class AdminController : Controller
    {
        public IActionResult Index() => View();

        public IActionResult UserAccounts() => View();

        public IActionResult UserStatus() => View();

        public IActionResult AuditLogs() => View();

        public IActionResult Reports() => View();
    }
}