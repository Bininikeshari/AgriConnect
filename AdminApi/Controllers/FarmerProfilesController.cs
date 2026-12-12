using AdminApi.IServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AdminApi.Controllers;

[ApiController]
[Route("api/farmer-profiles")]
[Authorize(Roles = "Supplier,Admin,Officer")]
public class FarmerProfilesController(
    IUserService service) : ControllerBase
{
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var user = await service.GetByIdAsync(id);

        if (user is null ||
            user.Role != "Farmer" ||
            !user.IsActive)
        {
            return NotFound();
        }

        if (User.IsInRole("Officer"))
            return Ok(new { user.Id, user.FullName });

        return Ok(new
        {
            user.Id,
            user.FullName,
            user.Email
        });
    }
}