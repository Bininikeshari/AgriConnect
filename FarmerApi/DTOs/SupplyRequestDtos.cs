using System.ComponentModel.DataAnnotations;

namespace FarmerApi.DTOs;

public class CreateSupplyRequestDto
{

    [Required, MaxLength(100)]
    public string ItemName { get; set; } = string.Empty;

    [Range(1, int.MaxValue)]
    public int Quantity { get; set; }

    [Required, MaxLength(50)]
    [RegularExpression(
            "^(Ampara|Anuradhapura|Badulla|Batticaloa|Colombo|Galle|Gampaha|Hambantota|Jaffna|Kalutara|Kandy|Kegalle|Kilinochchi|Kurunegala|Mannar|Matale|Matara|Monaragala|Mullaitivu|Nuwara Eliya|Polonnaruwa|Puttalam|Ratnapura|Trincomalee|Vavuniya)$",
        ErrorMessage = "Please select a valid delivery district.")]
    public string DeliveryDistrict { get; set; } = string.Empty;

    [Required, MaxLength(200)]
    public string DeliveryLocation { get; set; } = string.Empty;

    [Required]
    public DateTime PreferredDate { get; set; }
}

public class SupplyRequestResponseDto
{
    public int Id { get; set; }
    public int FarmerId { get; set; }
    public string? FarmerName { get; set; }
    public int? AssignedOfficerId { get; set; }
    public string ItemName { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public string DeliveryDistrict { get; set; } = string.Empty;
    public string DeliveryLocation { get; set; } = string.Empty;
    public DateTime PreferredDate { get; set; }
    public string Status { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}
public class SetRequestStatusDto
{
    [Required, RegularExpression("^(Approved|Rejected)$", ErrorMessage = "Status must be Approved or Rejected.")]
    public string Status { get; set; } = string.Empty;
}
