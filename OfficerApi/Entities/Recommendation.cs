using System.ComponentModel.DataAnnotations;

namespace OfficerApi.Entities;

public class Recommendation
{
    [Key]
    public int Id { get; set; }

    [Required]
    public int SupplyRequestId { get; set; }

    [Required]
    public int OfficerId { get; set; }

    [Required, MaxLength(1000)]
    public string Message { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}