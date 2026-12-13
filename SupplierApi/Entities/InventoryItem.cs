using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SupplierApi.Entities;

public class InventoryItem
{
    [Key]
    public int Id { get; set; }

    // The supplier's user id from the JWT token (AdminApi's database).
    [Required]
    public int SupplierId { get; set; }

    [Required, MaxLength(100)]
    public string ItemName { get; set; } = string.Empty;

    [Required, MaxLength(50)]
    public string Category { get; set; } = string.Empty;

    [Required, MaxLength(20)]
    public string Unit { get; set; } = "kg";

    public int QuantityAvailable { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal UnitPrice { get; set; }

    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}