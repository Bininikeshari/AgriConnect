using System.ComponentModel.DataAnnotations;

namespace FarmerApi.DTOs;

public class ConfirmOrderDto
{
    [Range(1, int.MaxValue)]
    public int SupplyRequestId { get; set; }

    [Range(1, int.MaxValue)]
    public int QuotationId { get; set; }
}

public class OrderResponseDto
{
    public int Id { get; set; }
    public int SupplyRequestId { get; set; }
    public int FarmerId { get; set; }
    public int SupplierId { get; set; }
    public string SupplierName { get; set; } = string.Empty;
    public int QuotationId { get; set; }
    public decimal AgreedPrice { get; set; }
    public string Status { get; set; } = string.Empty;
    public DateTime ConfirmedAt { get; set; }


    public string? DeliveryStatus { get; set; }
    public DateTime? ExpectedDate { get; set; }
    public DateTime? DeliveredAt { get; set; }
}

