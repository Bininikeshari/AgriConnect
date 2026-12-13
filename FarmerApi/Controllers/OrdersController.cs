using FarmerApi.DTOs;
using FarmerApi.IServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FarmerApi.Controllers;

[ApiController]
[Route("api/orders")]
[Authorize(Roles = "Farmer")]
public class OrdersController(IOrderService service) : ControllerBase
{
    private int FarmerId => int.Parse(User.FindFirst("sub")!.Value);

    [HttpPost("confirm")]
    public async Task<ActionResult<OrderResponseDto>> Confirm(ConfirmOrderDto dto)
    {
        var (order, error) = await service.ConfirmAsync(FarmerId, dto);
        return order is null ? BadRequest(new { message = error }) : Ok(order);
    }

    [HttpGet]
    public async Task<ActionResult<List<OrderResponseDto>>> GetMine()
        => Ok(await service.GetByFarmerAsync(FarmerId));
}