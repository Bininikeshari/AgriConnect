using AdminApi.Data;
using AdminApi.DTOs;
using AdminApi.Entities;
using AdminApi.IServices;
using Microsoft.EntityFrameworkCore;

namespace AdminApi.Services;

public class UserService(AdminDbContext db) : IUserService
{
    private static readonly string[] StaffRoles = [Roles.Officer, Roles.Admin];

    public async Task<(UserResponseDto? User, string? Error)> CreateStaffAsync(CreateStaffUserDto dto)
    {
        if (!StaffRoles.Contains(dto.Role))
            return (null, "Role must be Officer or Admin.");

        var email = dto.Email.Trim().ToLowerInvariant();
        if (await db.Users.AnyAsync(u => u.Email == email))
            return (null, "This email is already registered.");

        var user = new User
        {
            FullName = dto.FullName.Trim(),
            Email = email,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
            Role = dto.Role,
            District = dto.District
        };

        db.Users.Add(user);
        await db.SaveChangesAsync();
        return (ToDto(user), null);
    }

    public async Task<List<UserResponseDto>> GetAllAsync(string? role)
    {
        var query = db.Users.AsQueryable();

        if (!string.IsNullOrWhiteSpace(role))
            query = query.Where(u => u.Role == role);

        var users = await query.OrderBy(u => u.Id).ToListAsync();
        return users.Select(ToDto).ToList();
    }

    public async Task<UserResponseDto?> GetByIdAsync(int id)
    {
        var user = await db.Users.FindAsync(id);
        return user is null ? null : ToDto(user);
    }

    public async Task<UserResponseDto?> SetStatusAsync(int id, bool isActive)
    {
        var user = await db.Users.FindAsync(id);
        if (user is null) return null;

        user.IsActive = isActive;
        await db.SaveChangesAsync();
        return ToDto(user);
    }
    public async Task<UserResponseDto?> UpdateAsync(int id, UpdateUserDto dto)
    {
        var user = await db.Users.FindAsync(id);

        if (user is null)
            return null;

        user.FullName = dto.FullName.Trim();
        user.Email = dto.Email.Trim().ToLowerInvariant();

        user.District = user.Role == Roles.Admin
            ? null
            : dto.District?.Trim();
            

        await db.SaveChangesAsync();

        return ToDto(user);
    }
    private static UserResponseDto ToDto(User u) => new()
    {
        Id = u.Id,
        FullName = u.FullName,
        Email = u.Email,
        Role = u.Role,
        District = u.District,
        IsActive = u.IsActive,
        CreatedAt = u.CreatedAt
    };
}