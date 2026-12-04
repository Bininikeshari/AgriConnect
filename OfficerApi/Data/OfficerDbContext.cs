using Microsoft.EntityFrameworkCore;
using OfficerApi.Entities;

namespace OfficerApi.Data;

public class OfficerDbContext(DbContextOptions<OfficerDbContext> options) : DbContext(options)
{
    public DbSet<Verification> Verifications { get; set; }
    public DbSet<Recommendation> Recommendations { get; set; }
    public DbSet<ComplianceFlag> ComplianceFlags { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        
        modelBuilder.Entity<Verification>()
            .HasIndex(v => v.SupplyRequestId)
            .IsUnique();
    }
}