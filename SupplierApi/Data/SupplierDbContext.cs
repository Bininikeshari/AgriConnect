using Microsoft.EntityFrameworkCore;
using SupplierApi.Entities;

namespace SupplierApi.Data;

public class SupplierDbContext(DbContextOptions<SupplierDbContext> options) : DbContext(options)
{
    public DbSet<InventoryItem> InventoryItems { get; set; }
    public DbSet<Quotation> Quotations { get; set; }
    public DbSet<Delivery> Deliveries { get; set; }
    public DbSet<SupplierNotification> SupplierNotifications { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        
        modelBuilder.Entity<Quotation>()
            .HasIndex(q => new { q.SupplyRequestId, q.SupplierId })
            .IsUnique();

        modelBuilder.Entity<Delivery>()
            .HasOne(d => d.Quotation)
            .WithMany()
            .HasForeignKey(d => d.QuotationId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<SupplierNotification>()
            .HasIndex(n => new { n.SupplierId, n.SupplyRequestId })
            .IsUnique();
    }
}