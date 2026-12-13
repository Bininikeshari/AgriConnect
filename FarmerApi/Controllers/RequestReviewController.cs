using FarmerApi.Clients;
using FarmerApi.DTOs;
using FarmerApi.IServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Cryptography;
using System.Text;

namespace FarmerApi.Controllers;

[ApiController]
[Route("api/supply-requests/review")]
[Authorize(Roles = "Officer,Supplier,Admin")]
public class RequestReviewController(
    ISupplyRequestService service,
    AdminApiClient admin,
    SupplierApiClient supplier,
    IConfiguration config) : ControllerBase
{
    private int UserId => int.Parse(User.FindFirst("sub")!.Value);

    [HttpGet]
    public async Task<ActionResult<List<SupplyRequestResponseDto>>> GetAll(
        [FromQuery] string? status)
    {
        var items = await service.GetForReviewAsync(status);

        
        if (User.IsInRole("Officer"))
        {
            items = items.Where(r =>
                r.AssignedOfficerId == UserId)
                .ToList();
        }

        if (User.IsInRole("Supplier"))
        {
            try
            {
                var supplier = await admin.GetSupplierAsync(UserId);

                if (supplier is null ||
                    !supplier.IsActive ||
                    string.IsNullOrWhiteSpace(supplier.District))
                {
                    return Forbid();
                }

                items = items.Where(r =>
                    !string.IsNullOrWhiteSpace(r.DeliveryDistrict) &&
                    string.Equals(
                        r.DeliveryDistrict.Trim(),
                        supplier.District.Trim(),
                        StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }
            catch (Exception ex) when (
                ex is HttpRequestException or TaskCanceledException)
            {
                return StatusCode(503, new
                {
                    message = "The admin service is not reachable."
                });
            }
        }

        if (User.IsInRole("Officer"))
        {
            var names = new Dictionary<int, string?>();

            foreach (var item in items)
        {
            if (!names.ContainsKey(item.FarmerId))
            {
                try
                {
                    names[item.FarmerId] =
                        (await admin.GetFarmerAsync(item.FarmerId))?.FullName;
                }
                catch (Exception ex) when (
                    ex is HttpRequestException or TaskCanceledException)
                {
                    names[item.FarmerId] = null;
                }
            }

            item.FarmerName = names[item.FarmerId];
        }
    }

    return Ok(items);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<SupplyRequestResponseDto>> GetById(int id)
    {
        var item = await service.GetAnyByIdAsync(id);

        if (item is null)
            return NotFound();

        
        if (User.IsInRole("Officer") &&
            item.AssignedOfficerId != UserId)
        {
            return Forbid();
        }

        if (User.IsInRole("Supplier"))
        {
            try
            {
                var supplier = await admin.GetSupplierAsync(UserId);

                if (supplier is null ||
                    !supplier.IsActive ||
                    string.IsNullOrWhiteSpace(supplier.District))
                {
                    return Forbid();
                }

                if (string.IsNullOrWhiteSpace(item.DeliveryDistrict) ||
                    !string.Equals(
                        item.DeliveryDistrict.Trim(),
                        supplier.District.Trim(),
                        StringComparison.OrdinalIgnoreCase))
                {
                    return Forbid();
                }
            }
            catch (Exception ex) when (
                ex is HttpRequestException or TaskCanceledException)
            {
                return StatusCode(503, new
                {
                    message = "The admin service is not reachable."
                });
            }
        }

        return Ok(item);
    }

   
    [HttpPut("{id:int}/status")]
    [Authorize(Roles = "Officer")]
    public async Task<ActionResult<SupplyRequestResponseDto>> SetStatus(
        int id, SetRequestStatusDto dto)
    {
        var expectedKey = config["Services:OfficerInternalKey"];

        var providedKey =
            Request.Headers["X-Officer-Service-Key"].ToString();

        if (string.IsNullOrWhiteSpace(expectedKey) ||
            !CryptographicOperations.FixedTimeEquals(
                Encoding.UTF8.GetBytes(expectedKey),
                Encoding.UTF8.GetBytes(providedKey)))
        {
            return StatusCode(403, new
            {
                message = "Request decisions must be submitted through OfficerApi."
            });
        }

        var item = await service.GetAnyByIdAsync(id);

        if (item is null)
            return NotFound();

        if (item.AssignedOfficerId != UserId)
            return Forbid();

        if (item.Status != "Pending")
        {
            return BadRequest(new
            {
                message = "Only pending requests can be reviewed."
            });
        }

        try
        {
            var quotations =
                await supplier.GetQuotationsByRequestAsync(id);

            var hasValidQuotation = quotations.Any(q =>
                q.SupplyRequestId == id &&
                q.Status == "Submitted" &&
                q.UnitPrice > 0 &&
                q.TotalPrice > 0 &&
                q.StockQuantity >= item.Quantity &&
                q.DeliveryDays > 0);

            if (!hasValidQuotation)
            {
                return BadRequest(new
                {
                    message = "At least one valid supplier quotation is required."
                });
            }
        }
        catch (Exception ex) when (
            ex is HttpRequestException or TaskCanceledException)
        {
            return StatusCode(503, new
            {
                message = "The supplier service is not reachable."
            });
        }

        var (request, error) =
            await service.ReviewAsync(id, dto.Status);

        return request is null
            ? BadRequest(new { message = error })
            : Ok(request);
    }
}