using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SupplierApi.Clients;
using SupplierApi.DTOs;
using SupplierApi.IServices;
using System.Security.Cryptography;
using System.Text;

namespace SupplierApi.Controllers;

[ApiController]
[Route("api/quotations")]
[Authorize]
public class QuotationsController(
    IQuotationService service,
    FarmerApiClient farmer,IConfiguration config) : ControllerBase
{
    private int UserId => int.Parse(User.FindFirst("sub")!.Value);

    [HttpPost]
    [Authorize(Roles = "Supplier")]
    public async Task<ActionResult<QuotationResponseDto>> Create(CreateQuotationDto dto)
    {
        var (quotation, error) = await service.CreateAsync(UserId, dto);

        return quotation is null
            ? BadRequest(new { message = error })
            : CreatedAtAction(nameof(GetById), new { id = quotation.Id }, quotation);
    }

    [HttpGet("mine")]
    [Authorize(Roles = "Supplier")]
    public async Task<ActionResult<List<QuotationResponseDto>>> GetMine()
        => Ok(await service.GetMineAsync(UserId));

   
    [HttpGet("request/{requestId:int}")]
    [Authorize(Roles = "Farmer,Officer,Admin")]
    public async Task<ActionResult<List<QuotationResponseDto>>> GetByRequest(int requestId)
    {
        try
        {
            if (!await CanAccessRequestAsync(requestId))
                return Forbid();

            return Ok(await service.GetByRequestAsync(requestId));
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
        {
            return StatusCode(503, new
            {
                message = "The farmer service is not reachable."
            });
        }
    }

    [HttpGet("{id:int}")]
    [Authorize(Roles = "Farmer,Supplier,Officer,Admin")]
    public async Task<ActionResult<QuotationResponseDto>> GetById(int id)
    {
        var quotation = await service.GetByIdAsync(id);

        if (quotation is null)
            return NotFound();

        if (User.IsInRole("Supplier"))
        {
            if (quotation.SupplierId != UserId)
                return Forbid();

            return Ok(quotation);
        }

        try
        {
            if (!await CanAccessRequestAsync(quotation.SupplyRequestId))
                return Forbid();

            return Ok(quotation);
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
        {
            return StatusCode(503, new
            {
                message = "The farmer service is not reachable."
            });
        }
    }

    
   [HttpPut("{id:int}/accept")]
    [Authorize(Roles = "Farmer")]
    public async Task<ActionResult<QuotationResponseDto>> Accept(int id)
    {
        var expectedKey = config["Services:FarmerInternalKey"];

        var providedKey =
            Request.Headers["X-Farmer-Service-Key"].ToString();

        if (string.IsNullOrWhiteSpace(expectedKey) ||
            !CryptographicOperations.FixedTimeEquals(
                Encoding.UTF8.GetBytes(expectedKey),
                Encoding.UTF8.GetBytes(providedKey)))
        {
            return StatusCode(403, new
            {
                message = "Quotations must be accepted through FarmerApi order confirmation."
            });
        }

        var (quotation, error) = await service.AcceptAsync(id);

        return quotation is null
            ? BadRequest(new { message = error })
            : Ok(quotation);
    }

    private async Task<bool> CanAccessRequestAsync(int requestId)
    {
        if (User.IsInRole("Admin"))
            return true;

        if (User.IsInRole("Farmer"))
        {
            var request = await farmer.GetFarmerRequestAsync(requestId);

            return request is not null &&
                   request.FarmerId == UserId;
        }

        if (User.IsInRole("Officer"))
        {
            var request = await farmer.GetRequestAsync(requestId);

            return request is not null;
        }

        return false;
    }
}