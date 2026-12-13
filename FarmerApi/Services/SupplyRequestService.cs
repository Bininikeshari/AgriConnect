using FarmerApi.Clients;
using FarmerApi.Data;
using FarmerApi.DTOs;
using FarmerApi.Entities;
using FarmerApi.IServices;
using Microsoft.EntityFrameworkCore;

namespace FarmerApi.Services;

public class SupplyRequestService(
    FarmerDbContext db,
    AdminApiClient admin) : ISupplyRequestService
{
    public async Task<SupplyRequestResponseDto> CreateAsync(
        int farmerId, CreateSupplyRequestDto dto)
    {
        var officers = await admin.GetRegionalOfficersAsync(
            dto.DeliveryDistrict);

        var assignedOfficer = officers
            .Where(o => o.IsActive)
            .OrderBy(o => o.Id)
            .FirstOrDefault();

        var entity = new SupplyRequest
        {
            FarmerId = farmerId,
            AssignedOfficerId = assignedOfficer?.Id,
            ItemName = dto.ItemName,
            Quantity = dto.Quantity,
            DeliveryDistrict = dto.DeliveryDistrict,
            DeliveryLocation = dto.DeliveryLocation,
            PreferredDate = dto.PreferredDate
        };

        db.SupplyRequests.Add(entity);
        await db.SaveChangesAsync();

        return ToDto(entity);
    }

    public async Task<List<SupplyRequestResponseDto>> GetByFarmerAsync(int farmerId)
    {
        var items = await db.SupplyRequests
            .Where(r => r.FarmerId == farmerId)
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync();

        return items.Select(ToDto).ToList();
    }

    
    public async Task<SupplyRequestResponseDto?> GetByIdAsync(int id, int farmerId)
    {
        var entity = await db.SupplyRequests
            .FirstOrDefaultAsync(r => r.Id == id && r.FarmerId == farmerId);

        return entity is null ? null : ToDto(entity);
    }

    
    public async Task<List<SupplyRequestResponseDto>> GetForReviewAsync(string? status)
    {
        var query = db.SupplyRequests.AsQueryable();

        if (!string.IsNullOrWhiteSpace(status))
            query = query.Where(r => r.Status == status);

        var items = await query
            .OrderBy(r => r.CreatedAt)
            .ToListAsync();

        return items.Select(ToDto).ToList();
    }

    public async Task<SupplyRequestResponseDto?> GetAnyByIdAsync(int id)
    {
        var entity = await db.SupplyRequests.FindAsync(id);

        return entity is null ? null : ToDto(entity);
    }

    public async Task<(SupplyRequestResponseDto? Request, string? Error)> ReviewAsync(
        int id, string decision)
    {
        var entity = await db.SupplyRequests.FindAsync(id);

        if (entity is null)
            return (null, "Supply request not found.");

        if (entity.Status != "Pending")
            return (null, "Only pending requests can be reviewed.");

        entity.Status = decision;

        await db.SaveChangesAsync();

        return (ToDto(entity), null);
    }

    private static SupplyRequestResponseDto ToDto(SupplyRequest r) => new()
    {
        Id = r.Id,
        FarmerId = r.FarmerId,
        AssignedOfficerId = r.AssignedOfficerId,
        ItemName = r.ItemName,
        Quantity = r.Quantity,
        DeliveryDistrict = r.DeliveryDistrict,
        DeliveryLocation = r.DeliveryLocation,
        PreferredDate = r.PreferredDate,
        Status = r.Status,
        CreatedAt = r.CreatedAt
    };
}