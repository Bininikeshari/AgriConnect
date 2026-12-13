using Microsoft.EntityFrameworkCore;
using SupplierApi.Data;
using SupplierApi.DTOs;
using SupplierApi.Entities;
using SupplierApi.IServices;

namespace SupplierApi.Services;

public class DeliveryService(SupplierDbContext db) : IDeliveryService
{
    public async Task<List<DeliveryResponseDto>> GetMineAsync(int supplierId)
    {
        var items = await db.Deliveries
            .Include(d => d.Quotation)
            .Where(d => d.Quotation!.SupplierId == supplierId)
            .OrderByDescending(d => d.UpdatedAt)
            .ToListAsync();

        return items.Select(ToDto).ToList();
    }

    public async Task<(DeliveryResponseDto? Delivery, string? Error)> SetStatusAsync(int id, int supplierId, string status)
    {
       
        var delivery = await db.Deliveries
            .Include(d => d.Quotation)
            .FirstOrDefaultAsync(d => d.Id == id && d.Quotation!.SupplierId == supplierId);

        if (delivery is null) return (null, "Delivery not found.");
        if (delivery.Status == "Delivered") return (null, "This delivery is already completed.");

        delivery.Status = status;
        delivery.UpdatedAt = DateTime.UtcNow;
        if (status == "Delivered") delivery.DeliveredAt = DateTime.UtcNow;

        await db.SaveChangesAsync();
        return (ToDto(delivery), null);
    }

    public async Task<DeliveryResponseDto?> GetByRequestAsync(int supplyRequestId)
    {
        var delivery = await db.Deliveries.FirstOrDefaultAsync(d => d.SupplyRequestId == supplyRequestId);
        return delivery is null ? null : ToDto(delivery);
    }
    private static DeliveryResponseDto ToDto(Delivery d) => new()
    {
        Id = d.Id,
        QuotationId = d.QuotationId,
        SupplyRequestId = d.SupplyRequestId,
        Status = d.Status,
        ExpectedDate = d.ExpectedDate,
        DeliveredAt = d.DeliveredAt
    };
}