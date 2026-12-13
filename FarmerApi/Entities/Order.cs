using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FarmerApi.Entities;

public class Order
{
    [Key]
    public int Id { get; set; }

    // Foreign key
    [Required]
    public int SupplyRequestId { get; set; }
    public SupplyRequest? SupplyRequest { get; set; }

    [Required]
    public int FarmerId { get; set; }

    [Required]
    public int SupplierId { get; set; }

    [Required]
    public int QuotationId { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal AgreedPrice { get; set; }

    [Required, MaxLength(30)]
    public string Status { get; set; } = "Confirmed";

    public DateTime ConfirmedAt { get; set; } = DateTime.UtcNow;
}