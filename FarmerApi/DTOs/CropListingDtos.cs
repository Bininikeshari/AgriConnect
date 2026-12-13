using System.ComponentModel.DataAnnotations;

namespace FarmerApi.DTOs;

public class CreateCropListingDto
{

    [Required, MaxLength(100)]
    public string CropName { get; set; } = string.Empty;

    [Range(1, int.MaxValue)]
    public int QuantityKg { get; set; }

    [Range(0.01, 1000000)]
    public decimal PricePerKg { get; set; }

    [Required, MaxLength(100)]
    public string District { get; set; } = string.Empty;

    [Required]
    public DateTime HarvestDate { get; set; }
}

public class UpdateCropListingDto
{
    [Required, MaxLength(100)]
    public string CropName { get; set; } = string.Empty;

    [Range(1, int.MaxValue)]
    public int QuantityKg { get; set; }

    [Range(0.01, 1000000)]
    public decimal PricePerKg { get; set; }

    [Required, MaxLength(100)]
    public string District { get; set; } = string.Empty;

    [Required]
    public DateTime HarvestDate { get; set; }

    [RegularExpression("^(Available|Sold)$", ErrorMessage = "Status must be Available or Sold.")]
    public string Status { get; set; } = "Available";
}

public class CropListingResponseDto
{
    public int Id { get; set; }
    public int FarmerId { get; set; }

    public string FarmerName { get; set; } = string.Empty;
    public string FarmerEmail { get; set; } = string.Empty;

    public string CropName { get; set; } = string.Empty;
    public int QuantityKg { get; set; }
    public decimal PricePerKg { get; set; }
    public string District { get; set; } = string.Empty;
    public DateTime HarvestDate { get; set; }
    public string Status { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}