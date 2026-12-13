using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SupplierApi.DTOs;
using SupplierApi.IServices;

namespace SupplierApi.Controllers;

[ApiController]
[Route("api/deliveries")]
[Authorize]
public class DeliveriesController(IDeliveryService service) : ControllerBase
{
    private int UserId => int.Parse(User.FindFirst("sub")!.Value);

    [HttpGet]
    [Authorize(Roles = "Supplier")]
    public async Task<ActionResult<List<DeliveryResponseDto>>> GetMine()
        => Ok(await service.GetMineAsync(UserId));

    
    [HttpGet("request/{supplyRequestId:int}")]
    [Authorize(Roles = "Farmer,Admin")]
    public async Task<ActionResult<DeliveryResponseDto>> GetByRequest(int supplyRequestId)
    {
        var delivery = await service.GetByRequestAsync(supplyRequestId);
        return delivery is null ? NotFound() : Ok(delivery);
    }

    [HttpPut("{id:int}/status")]
    [Authorize(Roles = "Supplier")]
    public async Task<ActionResult<DeliveryResponseDto>> SetStatus(int id, SetDeliveryStatusDto dto)
    {
        var (delivery, error) = await service.SetStatusAsync(id, UserId, dto.Status);
        return delivery is null ? BadRequest(new { message = error }) : Ok(delivery);
    }
}