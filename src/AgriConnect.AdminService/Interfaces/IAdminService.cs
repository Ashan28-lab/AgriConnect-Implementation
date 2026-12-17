using System;
using System.Collections.Generic;
using System.Threading.Tasks;

using AgriConnect.AdminService.DTOs;
using AgriConnect.AdminService.Entities;

namespace AgriConnect.AdminService.Interfaces;

public interface IAdminService
{
    // --------------------------------------------------
    // 1. USER ACCOUNT MANAGEMENT
    // --------------------------------------------------

    Task<UserAccount> CreateUserAccountAsync(
        UserAccountCreateDto dto);

    Task<IReadOnlyList<UserAccount>> GetUserAccountsAsync();

    Task<UserStatusUpdateResponseDto> UpdateUserStatusAsync(
    Guid userId,
    UserStatusUpdateDto dto);


    // --------------------------------------------------
    // 2. PLATFORM USER MANAGEMENT
    // --------------------------------------------------

    Task<IReadOnlyList<PlatformUserDto>> GetPlatformUsersAsync();


    // --------------------------------------------------
    // 3. SERVICE HEALTH MONITORING
    // --------------------------------------------------

    Task<IReadOnlyList<ServiceHealthDto>> GetServiceHealthAsync();


    // --------------------------------------------------
    // 4. PLATFORM MONITORING
    // --------------------------------------------------

    Task<PlatformMonitoringDto> GetPlatformMonitoringAsync();


    // --------------------------------------------------
    // 5. PLATFORM ACTIVITIES
    // --------------------------------------------------

    Task<IReadOnlyList<PlatformActivityDto>> GetRecentActivitiesAsync();


    // --------------------------------------------------
    // 6. ADMIN DASHBOARD
    // --------------------------------------------------

    Task<DashboardSummaryDto> GetDashboardSummaryAsync();


    // --------------------------------------------------
    // 7. AUDIT LOG MANAGEMENT
    // --------------------------------------------------

    Task<IReadOnlyList<AuditLog>> GetAuditLogsAsync();


    // --------------------------------------------------
    // 8. ADMIN REPORTS
    // --------------------------------------------------

    Task<AdminReportDto> GetAdminReportAsync();

    
}