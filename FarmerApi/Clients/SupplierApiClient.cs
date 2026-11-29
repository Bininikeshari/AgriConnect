using System.Net.Http.Json;

namespace FarmerApi.Clients;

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
    public string Status { get; set; } = string.Empty;
}

public class DeliveryInfo
{
    public int SupplyRequestId { get; set; }
    public string Status { get; set; } = string.Empty;
    public DateTime ExpectedDate { get; set; }
    public DateTime? DeliveredAt { get; set; }
}

public class SupplierApiClient(HttpClient http)
{
    public async Task<QuotationInfo?> GetQuotationAsync(int id)
    {
        var response = await http.GetAsync($"api/quotations/{id}");

        return response.IsSuccessStatusCode
            ? await response.Content.ReadFromJsonAsync<QuotationInfo>()
            : null;
    }

    
    public async Task<List<QuotationInfo>> GetQuotationsByRequestAsync(
        int supplyRequestId)
    {
        var response = await http.GetAsync(
            $"api/quotations/request/{supplyRequestId}");

        response.EnsureSuccessStatusCode();

        return await response.Content
            .ReadFromJsonAsync<List<QuotationInfo>>() ?? [];
    }

    public async Task<bool> AcceptQuotationAsync(int id)
    {
        var response = await http.PutAsync(
            $"api/quotations/{id}/accept", null);

        return response.IsSuccessStatusCode;
    }

    public async Task<DeliveryInfo?> GetDeliveryByRequestAsync(
        int supplyRequestId)
    {
        var response = await http.GetAsync(
            $"api/deliveries/request/{supplyRequestId}");

        return response.IsSuccessStatusCode
            ? await response.Content.ReadFromJsonAsync<DeliveryInfo>()
            : null;
    }

    
    public async Task NotifyRegionalSuppliersAsync(int supplyRequestId)
    {
        var response = await http.PostAsync(
            $"api/notifications/request/{supplyRequestId}", null);

        response.EnsureSuccessStatusCode();
    }
}