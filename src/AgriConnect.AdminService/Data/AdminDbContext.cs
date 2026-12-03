using Microsoft.EntityFrameworkCore;
using AgriConnect.AdminService.Entities;

namespace AgriConnect.AdminService.Data;

public class AdminDbContext : DbContext
{
    public AdminDbContext(
        DbContextOptions<AdminDbContext> options)
        : base(options)
    {
    }

    public DbSet<UserAccount> UserAccounts { get; set; } = null!;

    public DbSet<AuditLog> AuditLogs { get; set; } = null!;

    public DbSet<UserStatusRecord> UserStatusRecords { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
    }
}