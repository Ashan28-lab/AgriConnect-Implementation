using Microsoft.EntityFrameworkCore;
using AgriConnect.AdminService.Data;
using AgriConnect.AdminService.DTOs;
using AgriConnect.AdminService.Entities;
using AgriConnect.AdminService.Interfaces;

namespace AgriConnect.AdminService.Services
{
    public class AdminService : IAdminService
    {
        private readonly AdminDbContext _context;

        public AdminService(AdminDbContext context)
        {
            _context = context;
        }

        // Create a new user account
        public async Task<UserAccount> CreateUserAccountAsync(
            UserAccountCreateDto dto)
        {
            var existingUser = await _context.UserAccounts
                .FirstOrDefaultAsync(u =>
                    u.PlatformUserId == dto.PlatformUserId ||
                    u.Email == dto.Email);

            if (existingUser != null)
            {
                throw new InvalidOperationException(
                    "User account already exists.");
            }

            var user = new UserAccount
            {
                PlatformUserId = dto.PlatformUserId,
                FullName = dto.FullName,
                Email = dto.Email,
                Role = dto.Role,
                Status = "Active",
                CreatedAtUtc = DateTime.UtcNow
            };

            _context.UserAccounts.Add(user);

            _context.AuditLogs.Add(new AuditLog
            {
                AdminUserId = Guid.Empty,
                Action = "User Account Created",
                TargetType = "UserAccount",
                TargetId = user.Id,
                Description = $"Created account for {user.FullName}",
                CreatedAtUtc = DateTime.UtcNow
            });

            await _context.SaveChangesAsync();

            return user;
        }

        // Get all user accounts
        public async Task<IReadOnlyList<UserAccount>> GetUserAccountsAsync()
        {
            return await _context.UserAccounts
                .AsNoTracking()
                .ToListAsync();
        }

        // Update user status
        public async Task<UserAccount> UpdateUserStatusAsync(
            Guid userId,
            UserStatusUpdateDto dto)
        {
            var user = await _context.UserAccounts
               .FirstOrDefaultAsync(u => u.Id == userId);

            if (user == null)
            {
                throw new KeyNotFoundException("User account not found.");
            }

            var previousStatus = user.Status;

            user.Status = dto.NewStatus;
            user.UpdatedAtUtc = DateTime.UtcNow;

            _context.UserStatusRecords.Add(new UserStatusRecord
            {
                PlatformUserId = user.PlatformUserId,
                PreviousStatus = previousStatus,
                NewStatus = dto.NewStatus,
                ChangedByAdminId = dto.ChangedByAdminId,
                Reason = dto.Reason,
                ChangedAtUtc = DateTime.UtcNow
            });

            _context.AuditLogs.Add(new AuditLog
            {
                AdminUserId = dto.ChangedByAdminId,
                Action = "User Status Updated",
                TargetType = "UserAccount",
                TargetId = user.Id,
                Description = dto.Reason,
                CreatedAtUtc = DateTime.UtcNow
            });

            await _context.SaveChangesAsync();

            return user;
        }

        // Get audit logs
        public async Task<IReadOnlyList<AuditLog>> GetAuditLogsAsync()
        {
            return await _context.AuditLogs
                .AsNoTracking()
                .OrderByDescending(a => a.CreatedAtUtc)
                .ToListAsync();
        }

        // Generate admin report
        public async Task<AdminReportDto> GetAdminReportAsync()
        {
            var totalUsers = await _context.UserAccounts.CountAsync();

            var activeUsers = await _context.UserAccounts
                .CountAsync(u => u.Status == "Active");

            var inactiveUsers = await _context.UserAccounts
                .CountAsync(u => u.Status != "Active");

            return new AdminReportDto
            {
                TotalUsers = totalUsers,
                ActiveUsers = activeUsers,
                InactiveUsers = inactiveUsers,
                TotalTransactions = 0,
                GeneratedAtUtc = DateTime.UtcNow
            };
        }
    }
}