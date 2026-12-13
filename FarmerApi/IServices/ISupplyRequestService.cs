using FarmerApi.DTOs;

namespace FarmerApi.IServices;

public interface ISupplyRequestService
{
    Task<SupplyRequestResponseDto> CreateAsync(int farmerId, CreateSupplyRequestDto dto);
    Task<List<SupplyRequestResponseDto>> GetByFarmerAsync(int farmerId);
    Task<SupplyRequestResponseDto?> GetByIdAsync(int id, int farmerId);
    
    Task<List<SupplyRequestResponseDto>> GetForReviewAsync(string? status);
    Task<SupplyRequestResponseDto?> GetAnyByIdAsync(int id);
    Task<(SupplyRequestResponseDto? Request, string? Error)> ReviewAsync(int id, string decision);
}