using System.Net.Http.Json;

namespace FarmerApi.Clients;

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
    public async Task<List<OfficerProfileInfo>> GetRegionalOfficersAsync(string district)
    {
        return await http.GetFromJsonAsync<List<OfficerProfileInfo>>(
            $"api/officer-profiles/regional?district={Uri.EscapeDataString(district)}"
        ) ?? [];
    }
    public async Task<FarmerProfileInfo?> GetFarmerAsync(int id)
    {
        var response = await http.GetAsync(
            $"api/farmer-profiles/{id}");

        return response.IsSuccessStatusCode
            ? await response.Content.ReadFromJsonAsync<FarmerProfileInfo>()
            : null;
    }
}
public class OfficerProfileInfo
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string? District { get; set; }
    public bool IsActive { get; set; }
}
public class FarmerProfileInfo
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
}