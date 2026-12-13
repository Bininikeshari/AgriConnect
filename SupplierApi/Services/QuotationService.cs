using Microsoft.EntityFrameworkCore;
using SupplierApi.Clients;
using SupplierApi.Data;
using SupplierApi.DTOs;
using SupplierApi.Entities;
using SupplierApi.IServices;

namespace SupplierApi.Services;

public class QuotationService(
    SupplierDbContext db,
    FarmerApiClient farmer,
    AdminApiClient admin) : IQuotationService
{
    public async Task<(QuotationResponseDto? Quotation, string? Error)> CreateAsync(
        int supplierId, CreateQuotationDto dto)
    {
        RequestInfo? request;

        try
        {
            request = await farmer.GetRequestAsync(dto.SupplyRequestId);
        }
        catch (HttpRequestException)
        {
            return (null, "The farmer service is not reachable. Please try again.");
        }

        if (request is null)
            return (null, "Supply request not found.");

        if (request.Status != "Pending")
            return (null, "Quotations can only be sent for pending requests.");

        if (dto.StockQuantity < request.Quantity)
            return (null, "Available stock is insufficient for this request.");

        if (await db.Quotations.AnyAsync(q =>
            q.SupplyRequestId == dto.SupplyRequestId &&
            q.SupplierId == supplierId))
        {
            return (null, "You have already sent a quotation for this request.");
        }

        var quotation = new Quotation
        {
            SupplyRequestId = dto.SupplyRequestId,
            SupplierId = supplierId,
            UnitPrice = dto.UnitPrice,
            TotalPrice = dto.UnitPrice * request.Quantity,
            StockQuantity = dto.StockQuantity,
            DeliveryDays = dto.DeliveryDays,
            Notes = dto.Notes
        };

        db.Quotations.Add(quotation);
        await db.SaveChangesAsync();

        return (ToDto(quotation), null);
    }

    public async Task<List<QuotationResponseDto>> GetMineAsync(int supplierId)
    {
        var items = await db.Quotations
            .Where(q => q.SupplierId == supplierId)
            .OrderByDescending(q => q.CreatedAt)
            .ToListAsync();

        var result = new List<QuotationResponseDto>();

        foreach (var item in items)
        {
            var dto = ToDto(item);

            
            if (item.Status == "Submitted")
            {
                try
                {
                    var request = await farmer.GetRequestAsync(
                        item.SupplyRequestId);

                    if (request?.Status == "Rejected")
                    {
                        dto.Status = "Request rejected";
                    }
                }
                catch (HttpRequestException)
                {
                
                }
                catch (TaskCanceledException)
                {
                   
                }
            }

            result.Add(dto);
        }

        return result;
    }

    public async Task<List<QuotationResponseDto>> GetByRequestAsync(int requestId)
    {
        var items = await db.Quotations
            .Where(q => q.SupplyRequestId == requestId)
            .OrderBy(q => q.TotalPrice)
            .ToListAsync();

        var result = new List<QuotationResponseDto>();

        foreach (var item in items)
        {
            result.Add(await ToDtoAsync(item));
        }

        return result;
    }

    public async Task<QuotationResponseDto?> GetByIdAsync(int id)
    {
        var quotation = await db.Quotations.FindAsync(id);

        return quotation is null
            ? null
            : await ToDtoAsync(quotation);
    }

   
    public async Task<(QuotationResponseDto? Quotation, string? Error)> AcceptAsync(int id)
    {
        var quotation = await db.Quotations.FindAsync(id);

        if (quotation is null)
            return (null, "Quotation not found.");

        if (quotation.Status != "Submitted")
            return (null, "This quotation is no longer open.");

        RequestInfo? request;

        try
        {
            request = await farmer.GetFarmerRequestAsync(
                quotation.SupplyRequestId);
        }
        catch (Exception ex) when (
            ex is HttpRequestException or TaskCanceledException)
        {
            return (null, "The farmer service is not reachable. Please try again.");
        }

        if (request is null)
            return (null, "Supply request not found or access denied.");

        if (request.Status != "Approved")
            return (null, "Only quotations for approved requests can be accepted.");

        var others = await db.Quotations
            .Where(q => q.SupplyRequestId == quotation.SupplyRequestId
                        && q.Id != quotation.Id
                        && q.Status == "Submitted")
            .ToListAsync();

        foreach (var other in others)
        {
            other.Status = "Rejected";
        }

        quotation.Status = "Accepted";

        db.Deliveries.Add(new Delivery
        {
            Quotation = quotation,
            SupplyRequestId = quotation.SupplyRequestId,
            ExpectedDate = DateTime.UtcNow.AddDays(
                quotation.DeliveryDays)
        });

        await db.SaveChangesAsync();

        return (ToDto(quotation), null);
    }

    private async Task<QuotationResponseDto> ToDtoAsync(Quotation q)
    {
        var dto = ToDto(q);

        try
        {
            var supplier = await admin.GetSupplierAsync(q.SupplierId);

            dto.SupplierName = supplier?.FullName ?? string.Empty;
        }
        catch (HttpRequestException)
        {
            dto.SupplierName = string.Empty;
        }
        catch (TaskCanceledException)
        {
            dto.SupplierName = string.Empty;
        }

        return dto;
    }

    private static QuotationResponseDto ToDto(Quotation q) => new()
    {
        Id = q.Id,
        SupplyRequestId = q.SupplyRequestId,
        SupplierId = q.SupplierId,
        UnitPrice = q.UnitPrice,
        TotalPrice = q.TotalPrice,
        StockQuantity = q.StockQuantity,
        DeliveryDays = q.DeliveryDays,
        Notes = q.Notes,
        Status = q.Status,
        CreatedAt = q.CreatedAt
    };
}