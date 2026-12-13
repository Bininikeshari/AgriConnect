namespace FarmerApi.DTOs;

public class CountItem
{
    public string Label { get; set; } = string.Empty;
    public int Count { get; set; }
}

public class PlatformSummaryDto
{
    public int TotalRequests { get; set; }
    public List<CountItem> RequestsByStatus { get; set; } = [];
    public int TotalOrders { get; set; }
    public decimal TotalOrderValue { get; set; }
    public int CropsAvailable { get; set; }
    public List<CountItem> CropsByDistrict { get; set; } = [];
}

public class AdminOrderDto
{
    public int Id { get; set; }
    public int SupplyRequestId { get; set; }
    public int FarmerId { get; set; }
    public int SupplierId { get; set; }
    public decimal AgreedPrice { get; set; }
    public string Status { get; set; } = string.Empty;
    public DateTime ConfirmedAt { get; set; }
}