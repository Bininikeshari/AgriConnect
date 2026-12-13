using FarmerApi.Data;
using FarmerApi.DTOs;
using FarmerApi.Entities;
using FarmerApi.IServices;
using Microsoft.EntityFrameworkCore;
using FarmerApi.Clients;

namespace FarmerApi.Services;

public class CropListingService(FarmerDbContext db,AdminApiClient admin) : ICropListingService
{
    public async Task<CropListingResponseDto> CreateAsync(int farmerId, CreateCropListingDto dto)
    {
        var entity = new CropListing
        {
            FarmerId = farmerId,
            CropName = dto.CropName,
            QuantityKg = dto.QuantityKg,
            PricePerKg = dto.PricePerKg,
            District = dto.District,
            HarvestDate = dto.HarvestDate
        };

        db.CropListings.Add(entity);
        await db.SaveChangesAsync();
        return ToDto(entity);
    }

    
    public async Task<List<CropListingResponseDto>> GetAvailableAsync(
    string? district, string? cropName)
    {
        var query = db.CropListings
            .Where(c => c.Status == "Available");

        if (!string.IsNullOrWhiteSpace(district))
            query = query.Where(c => c.District == district);

        if (!string.IsNullOrWhiteSpace(cropName))
            query = query.Where(c => c.CropName.Contains(cropName));

        var items = await query
            .OrderByDescending(c => c.CreatedAt)
            .ToListAsync();

        var results = new List<CropListingResponseDto>();

        var profiles = new Dictionary<int, FarmerProfileInfo?>();

        foreach (var item in items)
        {
            var dto = ToDto(item);

            try
            {
                if (!profiles.ContainsKey(item.FarmerId))
                {
                    profiles[item.FarmerId] =
                        await admin.GetFarmerAsync(item.FarmerId);
                }

                var farmer = profiles[item.FarmerId];

                if (farmer is not null)
                {
                    dto.FarmerName = farmer.FullName;
                    dto.FarmerEmail = farmer.Email;
                }
            }
            catch (Exception ex) when (
                ex is HttpRequestException or TaskCanceledException)
            {
                
            }

            results.Add(dto);
        }

        return results;
    }

    public async Task<List<CropListingResponseDto>> GetByFarmerAsync(int farmerId)
    {
        var items = await db.CropListings
            .Where(c => c.FarmerId == farmerId)
            .OrderByDescending(c => c.CreatedAt)
            .ToListAsync();

        return items.Select(ToDto).ToList();
    }

    public async Task<CropListingResponseDto?> GetByIdAsync(int id)
    {
        var entity = await db.CropListings.FindAsync(id);
        return entity is null ? null : ToDto(entity);
    }

    public async Task<CropListingResponseDto?> UpdateAsync(int id, int farmerId, UpdateCropListingDto dto)
    {
        var entity = await FindOwnedAsync(id, farmerId);
        if (entity is null) return null;

        entity.CropName = dto.CropName;
        entity.QuantityKg = dto.QuantityKg;
        entity.PricePerKg = dto.PricePerKg;
        entity.District = dto.District;
        entity.HarvestDate = dto.HarvestDate;
        entity.Status = dto.Status;

        await db.SaveChangesAsync();
        return ToDto(entity);
    }

    public async Task<bool> DeleteAsync(int id, int farmerId)
    {
        var entity = await FindOwnedAsync(id, farmerId);
        if (entity is null) return false;

        db.CropListings.Remove(entity);
        await db.SaveChangesAsync();
        return true;
    }

    // A farmer can only change their own croplist
    private Task<CropListing?> FindOwnedAsync(int id, int farmerId)
        => db.CropListings.FirstOrDefaultAsync(c => c.Id == id && c.FarmerId == farmerId);

    private static CropListingResponseDto ToDto(CropListing c) => new()
    {
        Id = c.Id,
        FarmerId = c.FarmerId,
        CropName = c.CropName,
        QuantityKg = c.QuantityKg,
        PricePerKg = c.PricePerKg,
        District = c.District,
        HarvestDate = c.HarvestDate,
        Status = c.Status,
        CreatedAt = c.CreatedAt
    };
}