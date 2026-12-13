using System.Net.Http.Json;

namespace OfficerApi.Clients;

public class QuotationInfo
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

public class SupplierApiClient(HttpClient http)
{
    public async Task<List<QuotationInfo>> GetQuotationsAsync(int requestId)
    {
        return await http.GetFromJsonAsync<List<QuotationInfo>>(
            $"api/quotations/request/{requestId}") ?? [];
    }
}