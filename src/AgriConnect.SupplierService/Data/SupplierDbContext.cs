using Microsoft.EntityFrameworkCore;
using AgriConnect.SupplierService.Entities;

namespace AgriConnect.SupplierService.Data;

public class SupplierDbContext : DbContext
{
    public SupplierDbContext(
        DbContextOptions<SupplierDbContext> options)
        : base(options)
    {
    }

    public DbSet<Supplier> Suppliers { get; set; } = null!;

    public DbSet<InventoryItem> InventoryItems { get; set; } = null!;

    public DbSet<Quotation> Quotations { get; set; } = null!;

    public DbSet<Delivery> Deliveries { get; set; } = null!;

    // New table for Farmer supply requests received by Suppliers
    public DbSet<IncomingSupplyRequest> IncomingSupplyRequests
        { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<InventoryItem>()
            .Property(x => x.QuantityAvailable)
            .HasPrecision(18, 2);

        modelBuilder.Entity<InventoryItem>()
            .Property(x => x.UnitPrice)
            .HasPrecision(18, 2);

        modelBuilder.Entity<Quotation>()
           .Property(x => x.AvailableQuantity)
           .HasPrecision(18, 3);

        modelBuilder.Entity<Quotation>()
          .Property(x => x.AvailableQuantity)
          .HasPrecision(18, 3);
    }
}