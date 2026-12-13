using OfficerApi.DTOs;

namespace OfficerApi.IServices;

public interface IVerificationService
{
    Task<(VerificationResponseDto? Verification, string? Error)>
        CreateAsync(int officerId, CreateVerificationDto dto);

    Task<List<VerificationResponseDto>>
        GetMineAsync(int officerId);

    Task<VerificationResponseDto?>
        GetRejectionAsync(int requestId);
}