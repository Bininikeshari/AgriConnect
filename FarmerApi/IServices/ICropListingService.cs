using FarmerApi.DTOs;

namespace FarmerApi.IServices;

public interface ICropListingService
{
    Task<CropListingResponseDto> CreateAsync(int farmerId, CreateCropListingDto dto);
    Task<List<CropListingResponseDto>> GetAvailableAsync(string? district, string? cropName);
    Task<List<CropListingResponseDto>> GetByFarmerAsync(int farmerId);
    Task<CropListingResponseDto?> GetByIdAsync(int id);
    Task<CropListingResponseDto?> UpdateAsync(int id, int farmerId, UpdateCropListingDto dto);
    Task<bool> DeleteAsync(int id, int farmerId);
}