using FarmerApi.Entities;
using Microsoft.EntityFrameworkCore;

namespace FarmerApi.Data;

public class FarmerDbContext(DbContextOptions<FarmerDbContext> options) : DbContext(options)
{
    public DbSet<SupplyRequest> SupplyRequests { get; set; }
    public DbSet<CropListing> CropListings { get; set; }
    public DbSet<Order> Orders { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Order>()
            .HasOne(o => o.SupplyRequest)
            .WithMany()
            .HasForeignKey(o => o.SupplyRequestId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}