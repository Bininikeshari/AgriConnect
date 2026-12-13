using FarmerApi.Data;
using FarmerApi.DTOs;
using FarmerApi.IServices;
using Microsoft.EntityFrameworkCore;

namespace FarmerApi.Services;

public class ReportService(FarmerDbContext db) : IReportService
{
    public async Task<PlatformSummaryDto> GetSummaryAsync()
    {
        var byStatus = await db.SupplyRequests
            .GroupBy(r => r.Status)
            .Select(g => new CountItem { Label = g.Key, Count = g.Count() })
            .ToListAsync();

        var byDistrict = await db.CropListings
            .Where(c => c.Status == "Available")
            .GroupBy(c => c.District)
            .Select(g => new CountItem { Label = g.Key, Count = g.Count() })
            .ToListAsync();

        return new PlatformSummaryDto
        {
            TotalRequests = await db.SupplyRequests.CountAsync(),
            RequestsByStatus = byStatus.OrderByDescending(x => x.Count).ToList(),
            TotalOrders = await db.Orders.CountAsync(),
            
            TotalOrderValue = await db.Orders.SumAsync(o => (decimal?)o.AgreedPrice) ?? 0m,
            CropsAvailable = await db.CropListings.CountAsync(c => c.Status == "Available"),
            CropsByDistrict = byDistrict.OrderByDescending(x => x.Count).ToList()
        };
    }

    public async Task<List<AdminOrderDto>> GetAllOrdersAsync()
    {
        var orders = await db.Orders
            .OrderByDescending(o => o.ConfirmedAt)
            .ToListAsync();

        return orders.Select(o => new AdminOrderDto
        {
            Id = o.Id,
            SupplyRequestId = o.SupplyRequestId,
            FarmerId = o.FarmerId,
            SupplierId = o.SupplierId,
            AgreedPrice = o.AgreedPrice,
            Status = o.Status,
            ConfirmedAt = o.ConfirmedAt
        }).ToList();
    }
}