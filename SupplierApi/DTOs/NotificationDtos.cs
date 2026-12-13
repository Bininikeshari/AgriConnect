using System.ComponentModel.DataAnnotations;

namespace SupplierApi.DTOs;

public class CreateNotificationDto
{
    [Range(1, int.MaxValue)]
    public int SupplierId { get; set; }

    [Range(1, int.MaxValue)]
    public int SupplyRequestId { get; set; }

    [Required, MaxLength(300)]
    public string Message { get; set; } = string.Empty;
}

public class NotificationResponseDto
{
    public int Id { get; set; }

    public int SupplierId { get; set; }

    public int SupplyRequestId { get; set; }

    public string Message { get; set; } = string.Empty;

    public bool IsRead { get; set; }

    public DateTime CreatedAt { get; set; }
}