using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FarmerApi.Entities;

public class CropListing
{
    [Key]
    public int Id { get; set; }

    [Required]
    public int FarmerId { get; set; }

    [Required, MaxLength(100)]
    public string CropName { get; set; } = string.Empty;

    [Required]
    public int QuantityKg { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal PricePerKg { get; set; }

    [Required, MaxLength(100)]
    public string District { get; set; } = string.Empty;

    public DateTime HarvestDate { get; set; }

    // Available, Sold
    [Required, MaxLength(30)]
    public string Status { get; set; } = "Available";

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}