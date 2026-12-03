
using Microsoft.EntityFrameworkCore;
using AgriConnect.OfficerService.Entities;

namespace AgriConnect.OfficerService.Data;

public class OfficerDbContext : DbContext
{
    public OfficerDbContext(
        DbContextOptions<OfficerDbContext> options)
        : base(options)
    {
    }

    public DbSet<Officer> Officers { get; set; } = null!;

    public DbSet<RequestReview> RequestReviews { get; set; } = null!;

    public DbSet<Recommendation> Recommendations { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
    }
}
