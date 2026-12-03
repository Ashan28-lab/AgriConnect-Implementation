using System.Collections.Generic;
using System.Threading.Tasks;
using System;
using AgriConnect.AdminService.DTOs;
using AgriConnect.AdminService.Entities;

namespace AgriConnect.AdminService.Interfaces;

public interface IAdminService
{
    Task<UserAccount> CreateUserAccountAsync(
        UserAccountCreateDto dto);

    Task<IReadOnlyList<UserAccount>> GetUserAccountsAsync();

    Task<UserAccount> UpdateUserStatusAsync(
        Guid userId,
        UserStatusUpdateDto dto);

    Task<IReadOnlyList<AuditLog>> GetAuditLogsAsync();

    Task<AdminReportDto> GetAdminReportAsync();
}