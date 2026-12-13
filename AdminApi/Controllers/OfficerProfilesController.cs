using AdminApi.IServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AdminApi.Controllers;

[ApiController]
[Route("api/officer-profiles")]
[Authorize(Roles = "Farmer,Admin")]
public class OfficerProfilesController(IUserService service) : ControllerBase
{
    [HttpGet("regional")]
    public async Task<IActionResult> GetRegional([FromQuery] string district)
    {
        if (string.IsNullOrWhiteSpace(district))
            return BadRequest(new { message = "District is required." });

        var users = await service.GetAllAsync("Officer");

        var officers = users
            .Where(u => u.IsActive &&
                !string.IsNullOrWhiteSpace(u.District) &&
                string.Equals(
                    u.District.Trim(),
                    district.Trim(),
                    StringComparison.OrdinalIgnoreCase))
            .OrderBy(u => u.Id)
            .Select(u => new
            {
                u.Id,
                u.FullName,
                u.District,
                u.IsActive
            })
            .ToList();

        return Ok(officers);
    }
}