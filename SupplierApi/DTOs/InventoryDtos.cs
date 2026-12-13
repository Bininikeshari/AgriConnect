using System.ComponentModel.DataAnnotations;

namespace SupplierApi.DTOs;


public class InventoryItemDto
{
    [Required, MaxLength(100)]
    public string ItemName { get; set; } = string.Empty;

    [Required, MaxLength(50)]
    public string Category { get; set; } = string.Empty;

    [Required, MaxLength(20)]
    public string Unit { get; set; } = "kg";

    [Range(0, int.MaxValue)]
    public int QuantityAvailable { get; set; }

    [Range(0.01, 1000000)]
    public decimal UnitPrice { get; set; }
}

public class InventoryItemResponseDto
{
    public int Id { get; set; }
    public int SupplierId { get; set; }
    public string ItemName { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public string Unit { get; set; } = string.Empty;
    public int QuantityAvailable { get; set; }
    public decimal UnitPrice { get; set; }
    public DateTime UpdatedAt { get; set; }
}