using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Mvc;

using AgriConnect.AdminService.DTOs;
using AgriConnect.AdminService.Interfaces;

namespace AgriConnect.AdminService.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(
    AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme,
    Roles = "Admin")]
public class AdminController : ControllerBase
{
    private readonly IAdminService _adminService;
    private readonly ILogger<AdminController> _logger;

    public AdminController(
        IAdminService adminService,
        ILogger<AdminController> logger)
    {
        _adminService = adminService;
        _logger = logger;
    }

    // ==================================================
    // 1. CREATE USER ACCOUNT
    // POST: api/Admin/users
    // ==================================================

    [HttpPost("users")]
    public async Task<IActionResult> CreateUserAccount(
        [FromBody] UserAccountCreateDto dto)
    {
        try
        {
            var result =
                await _adminService.CreateUserAccountAsync(dto);

            return CreatedAtAction(
                nameof(GetUserAccounts),
                new { id = result.Id },
                result);
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex, "Error creating user account.");

            return StatusCode(500, new
            {
                message = "Unable to create user account."
            });
        }
    }

    // ==================================================
    // 2. GET ADMIN USER ACCOUNTS
    // GET: api/Admin/users
    // ==================================================

    [HttpGet("users")]
    public async Task<IActionResult> GetUserAccounts()
    {
        try
        {
            var result =
                await _adminService.GetUserAccountsAsync();

            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex, "Error retrieving user accounts.");

            return StatusCode(500, new
            {
                message = "Unable to retrieve user accounts."
            });
        }
    }

    // ==================================================
// 3. UPDATE USER STATUS
// PUT: api/Admin/users/{userId}/status
// ==================================================

[HttpPut("users/{userId:guid}/status")]
public async Task<IActionResult> UpdateUserStatus(
    Guid userId,
    [FromBody] UserStatusUpdateDto dto)
{
    try
    {
        var result =
            await _adminService.UpdateUserStatusAsync(
                userId, dto);

        return Ok(result);
    }
    catch (KeyNotFoundException ex)
    {
        return NotFound(new { message = ex.Message });
    }
    catch (ArgumentException ex)
    {
        return BadRequest(new { message = ex.Message });
    }
    catch (InvalidOperationException ex)
    {
        _logger.LogWarning(
            ex, "User status update failed.");

        return StatusCode(502, new
        {
            message = ex.Message
        });
    }
    catch (Exception ex)
    {
        _logger.LogError(
            ex, "Error updating user status.");

        return StatusCode(500, new
        {
            message = "Unable to update user status."
        });
    }
}

    // ==================================================
    // 4. GET ALL PLATFORM USERS
    // GET: api/Admin/platform-users
    // ==================================================

    [HttpGet("platform-users")]
    public async Task<IActionResult> GetPlatformUsers()
    {
        try
        {
            var result =
                await _adminService.GetPlatformUsersAsync();

            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex, "Error retrieving platform users.");

            return StatusCode(500, new
            {
                message = "Unable to retrieve platform users."
            });
        }
    }

    // ==================================================
    // 5. SERVICE HEALTH
    // GET: api/Admin/service-health
    // ==================================================

    [HttpGet("service-health")]
    public async Task<IActionResult> GetServiceHealth()
    {
        try
        {
            var result =
                await _adminService.GetServiceHealthAsync();

            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex, "Error checking service health.");

            return StatusCode(500, new
            {
                message = "Unable to check service health."
            });
        }
    }

    // ==================================================
    // 6. PLATFORM MONITORING
    // GET: api/Admin/platform-monitoring
    // ==================================================

    [HttpGet("platform-monitoring")]
    public async Task<IActionResult> GetPlatformMonitoring()
    {
        try
        {
            var result =
                await _adminService.GetPlatformMonitoringAsync();

            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex, "Error retrieving platform monitoring data.");

            return StatusCode(500, new
            {
                message = "Unable to retrieve platform monitoring data."
            });
        }
    }

    // ==================================================
    // 7. RECENT PLATFORM ACTIVITIES
    // GET: api/Admin/activities
    // ==================================================

    [HttpGet("activities")]
    public async Task<IActionResult> GetRecentActivities()
    {
        try
        {
            var result =
                await _adminService.GetRecentActivitiesAsync();

            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex, "Error retrieving platform activities.");

            return StatusCode(500, new
            {
                message = "Unable to retrieve platform activities."
            });
        }
    }

    // ==================================================
    // 8. ADMIN DASHBOARD
    // GET: api/Admin/dashboard
    // ==================================================

    [HttpGet("dashboard")]
    public async Task<IActionResult> GetDashboardSummary()
    {
        try
        {
            var result =
                await _adminService.GetDashboardSummaryAsync();

            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex, "Error retrieving dashboard summary.");

            return StatusCode(500, new
            {
                message = "Unable to retrieve dashboard summary."
            });
        }
    }

    // ==================================================
    // 9. AUDIT LOGS
    // GET: api/Admin/audit-logs
    // ==================================================

    [HttpGet("audit-logs")]
    public async Task<IActionResult> GetAuditLogs()
    {
        try
        {
            var result =
                await _adminService.GetAuditLogsAsync();

            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex, "Error retrieving audit logs.");

            return StatusCode(500, new
            {
                message = "Unable to retrieve audit logs."
            });
        }
    }

    // ==================================================
    // 10. ADMIN REPORT
    // GET: api/Admin/report
    // ==================================================

    [HttpGet("report")]
    public async Task<IActionResult> GetAdminReport()
    {
        try
        {
            var result =
                await _adminService.GetAdminReportAsync();

            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex, "Error generating admin report.");

            return StatusCode(500, new
            {
                message = "Unable to generate admin report."
            });
        }
    }
}