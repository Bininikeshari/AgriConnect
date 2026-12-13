using Microsoft.EntityFrameworkCore;
using OfficerApi.Clients;
using OfficerApi.Data;
using OfficerApi.DTOs;
using OfficerApi.Entities;
using OfficerApi.IServices;

namespace OfficerApi.Services;

public class ComplianceService(OfficerDbContext db, FarmerApiClient farmer) : IComplianceService
{
    public async Task<(FlagResponseDto? Flag, string? Error)> CreateAsync(int officerId, CreateFlagDto dto)
    {
        try
        {
            if (await farmer.GetRequestAsync(dto.SupplyRequestId) is null)
                return (null, "Supply request not found.");
        }
        catch (HttpRequestException)
        {
            return (null, "The farmer service is not reachable. Please try again.");
        }

        if (await db.ComplianceFlags.AnyAsync(f => f.SupplyRequestId == dto.SupplyRequestId && f.Status == "Open"))
            return (null, "This request already has an open flag.");

        var flag = new ComplianceFlag
        {
            SupplyRequestId = dto.SupplyRequestId,
            OfficerId = officerId,
            Reason = dto.Reason.Trim()
        };

        db.ComplianceFlags.Add(flag);
        await db.SaveChangesAsync();
        return (ToDto(flag), null);
    }

    public async Task<List<FlagResponseDto>> GetAllAsync(string? status, int? officerId)
    {
        var query = db.ComplianceFlags.AsQueryable();

        if (officerId.HasValue)
            query = query.Where(f => f.OfficerId == officerId.Value);

        if (!string.IsNullOrWhiteSpace(status))
            query = query.Where(f => f.Status == status);

        var items = await query.OrderByDescending(f => f.CreatedAt).ToListAsync();
        return items.Select(ToDto).ToList();
    }
   public async Task<(FlagResponseDto? Flag, string? Error)> ResolveAsync(int id, int officerId)
    {
        var flag = await db.ComplianceFlags.FirstOrDefaultAsync(
            f => f.Id == id && f.OfficerId == officerId);

        if (flag is null) return (null, "Flag not found.");
        if (flag.Status == "Resolved") return (null, "This flag is already resolved.");

        flag.Status = "Resolved";
        flag.ResolvedAt = DateTime.UtcNow;
        await db.SaveChangesAsync();
        return (ToDto(flag), null);
    }

    private static FlagResponseDto ToDto(ComplianceFlag f) => new()
    {
        Id = f.Id,
        SupplyRequestId = f.SupplyRequestId,
        OfficerId = f.OfficerId,
        Reason = f.Reason,
        Status = f.Status,
        CreatedAt = f.CreatedAt,
        ResolvedAt = f.ResolvedAt
    };
}