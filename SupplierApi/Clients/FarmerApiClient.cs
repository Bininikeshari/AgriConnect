using System.Net.Http.Json;

namespace SupplierApi.Clients;

public class RequestInfo
{
    public int Id { get; set; }
    public int FarmerId { get; set; }
    public string ItemName { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public string DeliveryDistrict { get; set; } = string.Empty;
}

public class FarmerApiClient(HttpClient http)
{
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