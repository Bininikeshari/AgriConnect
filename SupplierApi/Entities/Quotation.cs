using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SupplierApi.Entities;

public class Quotation
{
    [Key]
    public int Id { get; set; }

   
    [Required]
    public int SupplyRequestId { get; set; }

    [Required]
    public int SupplierId { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal UnitPrice { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal TotalPrice { get; set; }

    public int StockQuantity { get; set; }

    public int DeliveryDays { get; set; }

    [MaxLength(500)]
    public string? Notes { get; set; }

    
    [Required, MaxLength(20)]
    public string Status { get; set; } = "Submitted";

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}