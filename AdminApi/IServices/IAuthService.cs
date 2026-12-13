using AdminApi.DTOs;

namespace AdminApi.IServices;

public interface IAuthService
{
    Task<(AuthResponseDto? Response, string? Error)> RegisterAsync(RegisterDto dto);
    Task<AuthResponseDto?> LoginAsync(LoginDto dto);
}