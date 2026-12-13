using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OfficerApi.Clients;
using OfficerApi.DTOs;
using OfficerApi.IServices;

namespace OfficerApi.Controllers;

[ApiController]
[Route("api/compliance")]
[Authorize(Roles = "Officer,Admin")]
public class ComplianceController(IComplianceService service, FarmerApiClient farmer) : ControllerBase
{
    private int UserId => int.Parse(User.FindFirst("sub")!.Value);

    
    [HttpGet("requests")]
    public async Task<IActionResult> GetRequests([FromQuery] string? status)
    {
        try { return Ok(await farmer.GetRequestsAsync(status)); }
        catch (HttpRequestException)
        {
            return StatusCode(503, new { message = "The farmer service is not reachable." });
        }
    }

    [HttpGet("flags")]
    public async Task<ActionResult<List<FlagResponseDto>>> GetFlags([FromQuery] string? status)
    {
        int? officerId = User.IsInRole("Admin") ? null : UserId;

        return Ok(await service.GetAllAsync(status, officerId));
    }

    [HttpPost("flags")]
    [Authorize(Roles = "Officer")]
    public async Task<ActionResult<FlagResponseDto>> CreateFlag(CreateFlagDto dto)
    {
        var (flag, error) = await service.CreateAsync(UserId, dto);
        return flag is null ? BadRequest(new { message = error }) : Ok(flag);
    }

    [HttpPut("flags/{id:int}/resolve")]
    [Authorize(Roles = "Officer")]
    public async Task<ActionResult<FlagResponseDto>> Resolve(int id)
    {
        var (flag, error) = await service.ResolveAsync(id, UserId);

        if (flag is null)
        {
            if (error == "Flag not found.")
                return NotFound(new { message = error });

            return BadRequest(new { message = error });
        }

        return Ok(flag);
    }
}