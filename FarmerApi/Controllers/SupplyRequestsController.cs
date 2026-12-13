using FarmerApi.Clients;
using FarmerApi.DTOs;
using FarmerApi.IServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FarmerApi.Controllers;

[ApiController]
[Route("api/supply-requests")]
[Authorize(Roles = "Farmer")]
public class SupplyRequestsController(
    ISupplyRequestService service,
    SupplierApiClient supplier,
    ILogger<SupplyRequestsController> logger) : ControllerBase
{
    private int FarmerId =>
        int.Parse(User.FindFirst("sub")!.Value);

    [HttpPost]
    public async Task<ActionResult<SupplyRequestResponseDto>> Create(
        CreateSupplyRequestDto dto)
    {
        if (dto.PreferredDate.Date < DateTime.UtcNow.Date)
            return BadRequest(new
            {
                message = "Preferred date cannot be in the past."
            });

        var created = await service.CreateAsync(FarmerId, dto);

        
        try
        {
            await supplier.NotifyRegionalSuppliersAsync(created.Id);
        }
        catch (HttpRequestException ex)
        {
            logger.LogWarning(ex,
                "Failed to notify suppliers for request {RequestId}.",
                created.Id);
        }
        catch (TaskCanceledException ex)
        {
            logger.LogWarning(ex,
                "Notification request timed out for request {RequestId}.",
                created.Id);
        }

        return CreatedAtAction(nameof(GetById),
            new { id = created.Id }, created);
    }

    [HttpGet]
    public async Task<ActionResult<List<SupplyRequestResponseDto>>> GetMine()
    {
        return Ok(await service.GetByFarmerAsync(FarmerId));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<SupplyRequestResponseDto>> GetById(int id)
    {
        var item = await service.GetByIdAsync(id, FarmerId);

        return item is null ? NotFound() : Ok(item);
    }
}