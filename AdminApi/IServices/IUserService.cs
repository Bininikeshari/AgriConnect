using AdminApi.DTOs;

namespace AdminApi.IServices;

public interface IUserService
{
    Task<(UserResponseDto? User, string? Error)> CreateStaffAsync(CreateStaffUserDto dto);
    Task<List<UserResponseDto>> GetAllAsync(string? role);
    Task<UserResponseDto?> GetByIdAsync(int id);
    Task<UserResponseDto?> SetStatusAsync(int id, bool isActive);
    Task<UserResponseDto?> UpdateAsync(int id, UpdateUserDto dto);
}