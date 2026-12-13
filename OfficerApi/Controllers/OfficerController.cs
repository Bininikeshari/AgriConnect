using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OfficerApi.Clients;
using OfficerApi.DTOs;
using OfficerApi.IServices;

namespace OfficerApi.Controllers;

[ApiController]
[Route("api/officer")]
[Authorize]
public class OfficerController(
    IVerificationService service,
    FarmerApiClient farmer,
    SupplierApiClient supplier) : ControllerBase
{
    private int OfficerId =>
        int.Parse(User.FindFirst("sub")!.Value);

    [Authorize(Roles = "Officer")]
    [HttpGet("me")]
    public IActionResult Me() => Ok(new
    {
        officerId = User.FindFirst("sub")?.Value,
        name = User.FindFirst("name")?.Value,
        role = User.FindFirst("role")?.Value
    });

    [Authorize(Roles = "Officer")]
    [HttpGet("pending")]
    public async Task<IActionResult> GetPending()
    {
        try
        {
            return Ok(await farmer.GetRequestsAsync("Pending"));
        }
        catch (HttpRequestException)
        {
            return StatusCode(503, new
            {
                message = "The farmer service is not reachable."
            });
        }
    }

    [Authorize(Roles = "Officer")]
    [HttpGet("pending/{requestId:int}/quotations")]
    public async Task<ActionResult<List<QuotationInfo>>>
        GetQuotations(int requestId)
    {
        try
        {
            var request = await farmer.GetRequestAsync(requestId);

            if (request is null)
                return NotFound(new
                {
                    message = "Supply request not found."
                });

            if (request.Status != "Pending")
                return BadRequest(new
                {
                    message = "This request is no longer pending."
                });

            return Ok(await supplier.GetQuotationsAsync(requestId));
        }
        catch (HttpRequestException)
        {
            return StatusCode(503, new
            {
                message = "A required service is not reachable."
            });
        }
    }

    [Authorize(Roles = "Officer")]
    [HttpPost("verifications")]
    public async Task<ActionResult<VerificationResponseDto>>
        Verify(CreateVerificationDto dto)
    {
        var (verification, error) =
            await service.CreateAsync(OfficerId, dto);

        return verification is null
            ? BadRequest(new { message = error })
            : Ok(verification);
    }

    [Authorize(Roles = "Officer")]
    [HttpGet("verifications")]
    public async Task<ActionResult<List<VerificationResponseDto>>>
        GetMine()
    {
        return Ok(await service.GetMineAsync(OfficerId));
    }

    [Authorize(Roles = "Farmer")]
    [HttpGet("verifications/request/{requestId:int}/rejection")]
    public async Task<IActionResult> GetRejection(int requestId)
    {
        if (!int.TryParse(
            User.FindFirst("sub")?.Value, out var farmerId))
        {
            return Unauthorized();
        }

        try
        {
            var request = await farmer.GetFarmerRequestAsync(requestId);

            if (request is null || request.FarmerId != farmerId)
            {
                return NotFound(new
                {
                    message = "Supply request not found or access denied."
                });
            }

            if (request.Status != "Rejected")
            {
                return BadRequest(new
                {
                    message = "This request has not been rejected."
                });
            }

            var verification =
                await service.GetRejectionAsync(requestId);

            if (verification is null)
            {
                return NotFound(new
                {
                    message = "Rejection record not found."
                });
            }

            return Ok(new
            {
                supplyRequestId = verification.SupplyRequestId,
                decision = verification.Decision,
                remarks = verification.Remarks,
                decidedAt = verification.DecidedAt
            });
        }
        catch (Exception ex) when (
            ex is HttpRequestException or TaskCanceledException)
        {
            return StatusCode(503, new
            {
                message = "The farmer service is not reachable."
            });
        }
    }
}