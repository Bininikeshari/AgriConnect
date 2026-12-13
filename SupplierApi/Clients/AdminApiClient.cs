using System.Net.Http.Json;

namespace SupplierApi.Clients;

public class SupplierProfileInfo
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string? District { get; set; }
    public bool IsActive { get; set; }
}

public class AdminApiClient(HttpClient http)
{
    public async Task<SupplierProfileInfo?> GetSupplierAsync(int id)
    {
        var response = await http.GetAsync(
            $"api/supplier-profiles/{id}");

        return response.IsSuccessStatusCode
            ? await response.Content.ReadFromJsonAsync<SupplierProfileInfo>()
            : null;
    }
    
    public async Task<List<SupplierProfileInfo>> GetRegionalSuppliersAsync(
        string district)
    {
        return await http.GetFromJsonAsync<List<SupplierProfileInfo>>(
            $"api/supplier-profiles/regional?district={Uri.EscapeDataString(district)}")
            ?? [];
    }
}