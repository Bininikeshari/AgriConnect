using OfficerApi.DTOs;

namespace OfficerApi.IServices;

public interface IComplianceService
{
    Task<(FlagResponseDto? Flag, string? Error)> CreateAsync(int officerId, CreateFlagDto dto);

    Task<List<FlagResponseDto>> GetAllAsync(string? status, int? officerId);

    Task<(FlagResponseDto? Flag, string? Error)> ResolveAsync(int id, int officerId);
}