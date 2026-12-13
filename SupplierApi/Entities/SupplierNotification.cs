using System.ComponentModel.DataAnnotations;

namespace SupplierApi.Entities;

public class SupplierNotification
{
    [Key]
    public int Id { get; set; }

    [Required]
    public int SupplierId { get; set; }

    [Required]
    public int SupplyRequestId { get; set; }

    [Required, MaxLength(300)]
    public string Message { get; set; } = string.Empty;

    public bool IsRead { get; set; } = false;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}