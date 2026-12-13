using OfficerApi.DTOs;

namespace OfficerApi.IServices;

public interface IRecommendationService
{
    Task<(RecommendationResponseDto? Recommendation, string? Error)> CreateAsync(int officerId, CreateRecommendationDto dto);
    Task<List<RecommendationResponseDto>> GetMineAsync(int officerId);
    Task<List<RecommendationResponseDto>> GetByRequestAsync(int requestId);
}