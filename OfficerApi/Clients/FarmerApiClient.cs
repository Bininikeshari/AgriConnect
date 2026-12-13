using System.Net.Http.Json;

namespace OfficerApi.Clients;

public class RequestInfo
{
    public int Id { get; set; }
    public int FarmerId { get; set; }
    public string? FarmerName { get; set; }
    public string ItemName { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public string DeliveryLocation { get; set; } = string.Empty;
    public DateTime PreferredDate { get; set; }
    public string Status { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}

public class FarmerApiClient(HttpClient http)
{
    public async Task<List<RequestInfo>> GetRequestsAsync(string? status)
    {
        var url = string.IsNullOrWhiteSpace(status)
            ? "api/supply-requests/review"
            : $"api/supply-requests/review?status={Uri.EscapeDataString(status)}";

        return await http.GetFromJsonAsync<List<RequestInfo>>(url) ?? [];
    }

    public async Task<bool> SetStatusAsync(int id, string status)
    {
        var response = await http.PutAsJsonAsync(
            $"api/supply-requests/review/{id}/status",
            new { status });

        return response.IsSuccessStatusCode;
    }

    public async Task<RequestInfo?> GetRequestAsync(int id)
    {
        var response = await http.GetAsync(
            $"api/supply-requests/review/{id}");

        return response.IsSuccessStatusCode
            ? await response.Content.ReadFromJsonAsync<RequestInfo>()
            : null;
    }

    
    public async Task<RequestInfo?> GetFarmerRequestAsync(int id)
    {
        var response = await http.GetAsync(
            $"api/supply-requests/{id}");

        return response.IsSuccessStatusCode
            ? await response.Content.ReadFromJsonAsync<RequestInfo>()
            : null;
    }
}