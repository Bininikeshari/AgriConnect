using AdminApi.DTOs;
using AdminApi.Entities;
using AdminApi.IServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AdminApi.Controllers;

[ApiController]
[Route("api/users")]
[Authorize(Roles = Roles.Admin)]
public class UsersController(IUserService service) : ControllerBase
{
    private int CurrentUserId => int.Parse(User.FindFirst("sub")!.Value);

    // Create an Officer or Admin account
    [HttpPost]
    public async Task<ActionResult<UserResponseDto>> CreateStaff(CreateStaffUserDto dto)
    {
        var (user, error) = await service.CreateStaffAsync(dto);
        return user is null
            ? BadRequest(new { message = error })
            : CreatedAtAction(nameof(GetById), new { id = user.Id }, user);
    }

    // List users, e.g. GET /api/users?role=Officer
    [HttpGet]
    public async Task<ActionResult<List<UserResponseDto>>> GetAll([FromQuery] string? role)
        => Ok(await service.GetAllAsync(role));

    [HttpGet("{id:int}")]
    public async Task<ActionResult<UserResponseDto>> GetById(int id)
    {
        var user = await service.GetByIdAsync(id);
        return user is null ? NotFound() : Ok(user);
    }

    // Activate or deactivate an account
    [HttpPut("{id:int}/status")]
    public async Task<ActionResult<UserResponseDto>> SetStatus(int id, SetUserStatusDto dto)
    {
        if (id == CurrentUserId && !dto.IsActive)
            return BadRequest(new { message = "You cannot deactivate your own account." });

        var user = await service.SetStatusAsync(id, dto.IsActive);
        return user is null ? NotFound() : Ok(user);
    }
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, UpdateUserDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.FullName))
            return BadRequest(new { message = "Full name is required." });

        var existing = await service.GetByIdAsync(id);

        if (existing is null)
            return NotFound();

        var email = dto.Email.Trim().ToLowerInvariant();

        var users = await service.GetAllAsync(null);

        if (users.Any(u => u.Id != id &&
            string.Equals(u.Email, email,
            StringComparison.OrdinalIgnoreCase)))
        {
            return BadRequest(new
            {
                message = "This email is already in use."
            });
        }

        if (existing.Role != "Admin")
        {
            var district = ValidDistricts.FirstOrDefault(d =>
                string.Equals(d, dto.District?.Trim(),
                StringComparison.OrdinalIgnoreCase));

            if (district is null)
                return BadRequest(new
                {
                    message = "Please select a valid district."
                });

            dto.District = district;
        }
        else
        {
            dto.District = null;
        }

        dto.Email = email;

        var updated = await service.UpdateAsync(id, dto);

        return updated is null ? NotFound() : Ok(updated);
    }
    
    private static readonly string[] ValidDistricts =
    [
        "Ampara", "Anuradhapura", "Badulla",
        "Batticaloa", "Colombo", "Galle",
        "Gampaha", "Hambantota", "Jaffna",
        "Kalutara", "Kandy", "Kegalle",
        "Kilinochchi", "Kurunegala", "Mannar",
        "Matale", "Matara", "Monaragala",
        "Mullaitivu", "Nuwara Eliya", "Polonnaruwa",
        "Puttalam", "Ratnapura", "Trincomalee",
        "Vavuniya"
    ];

}