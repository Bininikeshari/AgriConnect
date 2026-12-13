using System.ComponentModel.DataAnnotations;

namespace FarmerApi.Entities;

public class SupplyRequest
{
    [Key]
    public int Id { get; set; }

    [Required]
    public int FarmerId { get; set; }

    public int? AssignedOfficerId { get; set; }

    [Required, MaxLength(100)]
    public string ItemName { get; set; } = string.Empty;

    [Required]
    public int Quantity { get; set; }

    [Required, MaxLength(50)]
    public string DeliveryDistrict { get; set; } = string.Empty;

    [Required, MaxLength(200)]
    public string DeliveryLocation { get; set; } = string.Empty;

    [Required]
    public DateTime PreferredDate { get; set; }

    [Required, MaxLength(30)]
    public string Status { get; set; } = "Pending";

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}