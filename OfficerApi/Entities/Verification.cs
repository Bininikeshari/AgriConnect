using System.ComponentModel.DataAnnotations;

namespace OfficerApi.Entities;

public class Verification
{
    [Key]
    public int Id { get; set; }

    // Lives in FarmerApi's database, so we only store the id (no foreign key).
    [Required]
    public int SupplyRequestId { get; set; }

    // The officer's user id from the JWT token (AdminApi's database).
    [Required]
    public int OfficerId { get; set; }

    // Approved or Rejected
    [Required, MaxLength(20)]
    public string Decision { get; set; } = string.Empty;

    [MaxLength(500)]
    public string? Remarks { get; set; }

    public DateTime DecidedAt { get; set; } = DateTime.UtcNow;
}