using AdminApi.Entities;
using Microsoft.EntityFrameworkCore;

namespace AdminApi.Data;

public static class DbSeeder
{
    
    public static async Task SeedAsync(AdminDbContext db, IConfiguration config)
    {
        if (await db.Users.AnyAsync(u => u.Role == Roles.Admin))
            return;

        var email = config["SeedAdmin:Email"];
        var password = config["SeedAdmin:Password"];
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            return; 
        db.Users.Add(new User
        {
            FullName = "System Admin",
            Email = email.Trim().ToLowerInvariant(),
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(password),
            Role = Roles.Admin
        });

        await db.SaveChangesAsync();
    }
}