using System.ComponentModel.DataAnnotations;

namespace SupplierApi.DTOs;

public class CreateQuotationDto
{
    [Range(1, int.MaxValue)]
    public int SupplyRequestId { get; set; }

    [Range(0.01, 1000000)]
    public decimal UnitPrice { get; set; }

    [Range(1, int.MaxValue)]
    public int StockQuantity { get; set; }

    [Range(1, 365)]
    public int DeliveryDays { get; set; }

    [MaxLength(500)]
    public string? Notes { get; set; }
}

public class QuotationResponseDto
{
    public int Id { get; set; }
    public int SupplyRequestId { get; set; }
    public int SupplierId { get; set; }
    public string SupplierName { get; set; } = string.Empty;
    public decimal UnitPrice { get; set; }
    public decimal TotalPrice { get; set; }
    public int StockQuantity { get; set; }
    public int DeliveryDays { get; set; }
    public string? Notes { get; set; }
    public string Status { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}

public class SetDeliveryStatusDto
{
    [Required, RegularExpression("^(InTransit|Delivered)$", ErrorMessage = "Status must be InTransit or Delivered.")]
    public string Status { get; set; } = string.Empty;
}

public class DeliveryResponseDto
{
    public int Id { get; set; }
    public int QuotationId { get; set; }
    public int SupplyRequestId { get; set; }
    public string Status { get; set; } = string.Empty;
    public DateTime ExpectedDate { get; set; }
    public DateTime? DeliveredAt { get; set; }
}