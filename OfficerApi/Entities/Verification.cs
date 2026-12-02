using System.ComponentModel.DataAnnotations;

namespace OfficerApi.Entities;

public class Verification
{
    [Key]
    public int Id { get; set; }

    
    [Required]
    public int SupplyRequestId { get; set; }

    
    [Required]
    public int OfficerId { get; set; }

    
    [Required, MaxLength(20)]
    public string Decision { get; set; } = string.Empty;

    [MaxLength(500)]
    public string? Remarks { get; set; }

    public DateTime DecidedAt { get; set; } = DateTime.UtcNow;
}