using Microsoft.EntityFrameworkCore;
using OfficerApi.Clients;
using OfficerApi.Data;
using OfficerApi.DTOs;
using OfficerApi.Entities;
using OfficerApi.IServices;

namespace OfficerApi.Services;

public class RecommendationService(OfficerDbContext db, FarmerApiClient farmer) : IRecommendationService
{
    public async Task<(RecommendationResponseDto? Recommendation, string? Error)> CreateAsync(
        int officerId, CreateRecommendationDto dto)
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

        var recommendation = new Recommendation
        {
            SupplyRequestId = dto.SupplyRequestId,
            OfficerId = officerId,
            Message = dto.Message.Trim()
        };

        db.Recommendations.Add(recommendation);
        await db.SaveChangesAsync();
        return (ToDto(recommendation), null);
    }

    public async Task<List<RecommendationResponseDto>> GetMineAsync(int officerId)
    {
        var items = await db.Recommendations
            .Where(r => r.OfficerId == officerId)
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync();

        return items.Select(ToDto).ToList();
    }

    public async Task<List<RecommendationResponseDto>> GetByRequestAsync(int requestId)
    {
        var items = await db.Recommendations
            .Where(r => r.SupplyRequestId == requestId)
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync();

        return items.Select(ToDto).ToList();
    }

    private static RecommendationResponseDto ToDto(Recommendation r) => new()
    {
        Id = r.Id,
        SupplyRequestId = r.SupplyRequestId,
        OfficerId = r.OfficerId,
        Message = r.Message,
        CreatedAt = r.CreatedAt
    };
}