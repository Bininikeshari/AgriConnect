using SupplierApi.Clients;
using SupplierApi.DTOs;
using SupplierApi.IServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace SupplierApi.Controllers;

[ApiController]
[Route("api/notifications")]
[Authorize]
public class NotificationsController(
    INotificationService service,
    FarmerApiClient farmer,
    AdminApiClient admin) : ControllerBase
{
    private int UserId => int.Parse(User.FindFirst("sub")!.Value);

    
    [HttpPost("request/{supplyRequestId:int}")]
    [Authorize(Roles = "Farmer")]
    public async Task<IActionResult> CreateForRequest(int supplyRequestId)
    {
        try
        {
            var request = await farmer.GetFarmerRequestAsync(supplyRequestId);

            if (request is null || request.FarmerId != UserId)
                return NotFound(new
                {
                    message = "Supply request not found."
                });

            if (request.Status != "Pending")
                return BadRequest(new
                {
                    message = "Only pending requests can generate notifications."
                });

            if (string.IsNullOrWhiteSpace(request.DeliveryDistrict))
                return BadRequest(new
                {
                    message = "Delivery district is required."
                });

            var suppliers = await admin.GetRegionalSuppliersAsync(
                request.DeliveryDistrict);

            var message =
                $"New supply request: {request.ItemName} - " +
                $"{request.Quantity} units in {request.DeliveryDistrict}.";

            if (message.Length > 300)
                message = message[..300];

            foreach (var supplier in suppliers)
            {
                await service.CreateAsync(new CreateNotificationDto
                {
                    SupplierId = supplier.Id,
                    SupplyRequestId = request.Id,
                    Message = message
                });
            }

            return Ok(new
            {
                message = "Regional notifications processed successfully.",
                supplierCount = suppliers.Count
            });
        }
        catch (HttpRequestException)
        {
            return StatusCode(503, new
            {
                message = "A required service is unavailable."
            });
        }
        catch (TaskCanceledException)
        {
            return StatusCode(503, new
            {
                message = "A required service did not respond in time."
            });
        }
    }

    [HttpGet("mine")]
    [Authorize(Roles = "Supplier")]
    public async Task<ActionResult<List<NotificationResponseDto>>> GetMine()
    {
        return Ok(await service.GetMineAsync(UserId));
    }

  
    [HttpGet("unread-count")]
    [Authorize(Roles = "Supplier")]
    public async Task<IActionResult> GetUnreadCount()
    {
        var count = await service.GetUnreadCountAsync(UserId);

        return Ok(new { count });
    }

    
    [HttpPut("{id:int}/read")]
    [Authorize(Roles = "Supplier")]
    public async Task<IActionResult> MarkAsRead(int id)
    {
        var updated = await service.MarkAsReadAsync(id, UserId);

        if (!updated)
            return NotFound(new
            {
                message = "Notification not found."
            });

        return Ok(new
        {
            message = "Notification marked as read."
        });
    }
}