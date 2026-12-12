using System.ComponentModel.DataAnnotations;

namespace AdminApi.Entities;

public class User
{
    [Key]
    public int Id { get; set; }

    [Required, MaxLength(100)]
    public string FullName { get; set; } = string.Empty;

    [Required, MaxLength(150)]
    public string Email { get; set; } = string.Empty;

    [Required]
    public string PasswordHash { get; set; } = string.Empty;

   
    [Required, MaxLength(20)]
    public string Role { get; set; } = Roles.Farmer;

   
    [MaxLength(100)]
    public string? District { get; set; }

    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}