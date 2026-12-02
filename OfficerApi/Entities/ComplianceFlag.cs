using System.ComponentModel.DataAnnotations;

namespace OfficerApi.Entities;

public class ComplianceFlag
{
    [Key]
    public int Id { get; set; }

    // Lives in FarmerApi's database, so we only store the id (no foreign key).
    [Required]
    public int SupplyRequestId { get; set; }

    [Required]
    public int OfficerId { get; set; }

    [Required, MaxLength(500)]
    public string Reason { get; set; } = string.Empty;

    // Open or Resolved
    [Required, MaxLength(20)]
    public string Status { get; set; } = "Open";

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? ResolvedAt { get; set; }
}