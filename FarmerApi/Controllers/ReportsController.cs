using FarmerApi.DTOs;
using FarmerApi.IServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FarmerApi.Controllers;

[ApiController]
[Route("api/reports")]
[Authorize(Roles = "Admin")]
public class ReportsController(IReportService service) : ControllerBase
{
    [HttpGet("summary")]
    public async Task<ActionResult<PlatformSummaryDto>> GetSummary()
        => Ok(await service.GetSummaryAsync());

    
    [HttpGet("orders")]
    public async Task<ActionResult<List<AdminOrderDto>>> GetOrders()
        => Ok(await service.GetAllOrdersAsync());
}