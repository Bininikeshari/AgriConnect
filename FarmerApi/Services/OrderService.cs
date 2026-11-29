using FarmerApi.Clients;
using FarmerApi.Data;
using FarmerApi.DTOs;
using FarmerApi.Entities;
using FarmerApi.IServices;
using Microsoft.EntityFrameworkCore;

namespace FarmerApi.Services;

public class OrderService(FarmerDbContext db, SupplierApiClient supplier) : IOrderService
{
    public async Task<(OrderResponseDto? Order, string? Error)> ConfirmAsync(int farmerId, ConfirmOrderDto dto)
    {
        var request = await db.SupplyRequests
            .FirstOrDefaultAsync(r => r.Id == dto.SupplyRequestId && r.FarmerId == farmerId);

        if (request is null) return (null, "Supply request not found.");
        if (request.Status != "Approved") return (null, "Only an approved request can be confirmed.");

        try
        {
            var quotation = await supplier.GetQuotationAsync(dto.QuotationId);
            if (quotation is null || quotation.SupplyRequestId != request.Id)
                return (null, "Quotation not found for this request.");
            if (quotation.Status != "Submitted")
                return (null, "This quotation is no longer open.");

            
            if (!await supplier.AcceptQuotationAsync(quotation.Id))
                return (null, "The supplier service could not accept this quotation.");

            var order = new Order
            {
                SupplyRequestId = request.Id,
                FarmerId = farmerId,
                SupplierId = quotation.SupplierId,
                QuotationId = quotation.Id,
                AgreedPrice = quotation.TotalPrice
            };

            request.Status = "Confirmed";
            db.Orders.Add(order);
            await db.SaveChangesAsync();

            var response = ToDto(order);
            response.SupplierName = quotation.SupplierName;

            return (response, null);
        }
        catch (HttpRequestException)
        {
            return (null, "The supplier service is not reachable. Please try again.");
        }
    }

    public async Task<List<OrderResponseDto>> GetByFarmerAsync(int farmerId)
{
    var orders = await db.Orders
        .Where(o => o.FarmerId == farmerId)
        .OrderByDescending(o => o.ConfirmedAt)
        .ToListAsync();

    var dtos = orders.Select(ToDto).ToList();

    await Task.WhenAll(dtos.Select(async dto =>
    {
        
        try
        {
            var quotation = await supplier.GetQuotationAsync(dto.QuotationId);

            if (quotation is not null)
            {
                dto.SupplierName = quotation.SupplierName;
            }
        }
        catch (Exception ex) when (
            ex is HttpRequestException or TaskCanceledException)
        {
            
        }

        
        try
        {
            var delivery = await supplier.GetDeliveryByRequestAsync(
                dto.SupplyRequestId);

            if (delivery is not null)
            {
                dto.DeliveryStatus = delivery.Status;
                dto.ExpectedDate = delivery.ExpectedDate;
                dto.DeliveredAt = delivery.DeliveredAt;
            }
        }
        catch (Exception ex) when (
            ex is HttpRequestException or TaskCanceledException)
        {
            
        }
    }));

    return dtos;
}

    private static OrderResponseDto ToDto(Order o) => new()
    {
        Id = o.Id,
        SupplyRequestId = o.SupplyRequestId,
        FarmerId = o.FarmerId,
        SupplierId = o.SupplierId,
        QuotationId = o.QuotationId,
        AgreedPrice = o.AgreedPrice,
        Status = o.Status,
        ConfirmedAt = o.ConfirmedAt
    };
}