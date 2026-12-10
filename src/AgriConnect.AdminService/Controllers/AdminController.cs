using Microsoft.AspNetCore.Mvc;
using AgriConnect.AdminService.DTOs;
using AgriConnect.AdminService.Interfaces;

namespace AgriConnect.AdminService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AdminController : ControllerBase
    {
        private readonly IAdminService _adminService;

        public AdminController(IAdminService adminService)
        {
            _adminService = adminService;
        }

        [HttpPost("users")]
        public async Task<IActionResult> CreateUserAccount(
            [FromBody] UserAccountCreateDto dto)
        {
            var result = await _adminService.CreateUserAccountAsync(dto);
            return Ok(result);
        }

        [HttpGet("users")]
        public async Task<IActionResult> GetUserAccounts()
        {
            var result = await _adminService.GetUserAccountsAsync();
            return Ok(result);
        }

        [HttpPut("users/{userId:guid}/status")]
        public async Task<IActionResult> UpdateUserStatus(
            Guid userId,
            [FromBody] UserStatusUpdateDto dto)
        {
            var result = await _adminService.UpdateUserStatusAsync(userId, dto);
            return Ok(result);
        }

        [HttpGet("audit-logs")]
        public async Task<IActionResult> GetAuditLogs()
        {
            var result = await _adminService.GetAuditLogsAsync();
            return Ok(result);
        }

        [HttpGet("report")]
        public async Task<IActionResult> GetAdminReport()
        {
            var result = await _adminService.GetAdminReportAsync();
            return Ok(result);
        }
    }
}