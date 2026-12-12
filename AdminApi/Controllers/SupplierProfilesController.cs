using AdminApi.IServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AdminApi.Controllers;

[ApiController]
[Route("api/supplier-profiles")]
[Authorize(Roles = "Farmer,Officer,Supplier,Admin")]
public class SupplierProfilesController(IUserService service) : ControllerBase
{
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var user = await service.GetByIdAsync(id);

        if (user is null || user.Role != "Supplier")
            return NotFound();

        return Ok(new
        {
            user.Id,
            user.FullName,
            user.District,
            user.IsActive
        });
    }
    [HttpGet("regional")]
    [Authorize(Roles = "Farmer,Admin")]
    public async Task<IActionResult> GetRegional(
        [FromQuery] string district)
    {
        if (string.IsNullOrWhiteSpace(district))
            return BadRequest(new
            {
                message = "District is required."
            });

        var users = await service.GetAllAsync("Supplier");

        var suppliers = users
            .Where(u =>
                u.IsActive &&
                !string.IsNullOrWhiteSpace(u.District) &&
                string.Equals(
                    u.District.Trim(),
                    district.Trim(),
                    StringComparison.OrdinalIgnoreCase))
            .Select(u => new
            {
                u.Id,
                u.FullName,
                u.District,
                u.IsActive
            })
            .ToList();

        return Ok(suppliers);
    }
}