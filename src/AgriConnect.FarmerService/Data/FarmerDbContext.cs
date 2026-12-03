
using Microsoft.EntityFrameworkCore;
using AgriConnect.FarmerService.Entities;

namespace AgriConnect.FarmerService.Data;

public class FarmerDbContext : DbContext
{
    public FarmerDbContext(
        DbContextOptions<FarmerDbContext> options)
        : base(options)
    {
    }

    public DbSet<Farmer> Farmers { get; set; } = null!;

    public DbSet<SupplyRequest> SupplyRequests { get; set; } = null!;

    public DbSet<CropListing> CropListings { get; set; } = null!;

    public DbSet<Order> Orders { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<SupplyRequest>()
            .Property(x => x.Quantity)
            .HasPrecision(18, 2);

        modelBuilder.Entity<CropListing>()
            .Property(x => x.QuantityAvailable)
            .HasPrecision(18, 2);

        modelBuilder.Entity<CropListing>()
            .Property(x => x.PricePerUnit)
            .HasPrecision(18, 2);

        modelBuilder.Entity<Order>()
            .Property(x => x.TotalAmount)
            .HasPrecision(18, 2);

        modelBuilder.Entity<Order>()
            .Property(x => x.UnitPrice)
            .HasPrecision(18, 2);
    }
}
