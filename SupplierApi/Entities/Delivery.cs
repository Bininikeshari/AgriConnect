using System.ComponentModel.DataAnnotations;

namespace SupplierApi.Entities;

public class Delivery
{
    [Key]
    public int Id { get; set; }

   
    [Required]
    public int QuotationId { get; set; }
    public Quotation? Quotation { get; set; }

    [Required]
    public int SupplyRequestId { get; set; }

    
    [Required, MaxLength(20)]
    public string Status { get; set; } = "Scheduled";

    public DateTime ExpectedDate { get; set; }

    public DateTime? DeliveredAt { get; set; }

    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}