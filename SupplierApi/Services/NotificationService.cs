using Microsoft.EntityFrameworkCore;
using SupplierApi.Data;
using SupplierApi.DTOs;
using SupplierApi.Entities;
using SupplierApi.IServices;

namespace SupplierApi.Services;

public class NotificationService(SupplierDbContext db) : INotificationService
{
    public async Task<NotificationResponseDto> CreateAsync(
        CreateNotificationDto dto)
    {
        
        var existing = await db.SupplierNotifications
            .FirstOrDefaultAsync(n =>
                n.SupplierId == dto.SupplierId &&
                n.SupplyRequestId == dto.SupplyRequestId);

        if (existing is not null)
            return ToDto(existing);

        var notification = new SupplierNotification
        {
            SupplierId = dto.SupplierId,
            SupplyRequestId = dto.SupplyRequestId,
            Message = dto.Message
        };

        db.SupplierNotifications.Add(notification);
        await db.SaveChangesAsync();

        return ToDto(notification);
    }

    public async Task<List<NotificationResponseDto>> GetMineAsync(
        int supplierId)
    {
        var items = await db.SupplierNotifications
            .Where(n => n.SupplierId == supplierId)
            .OrderByDescending(n => n.CreatedAt)
            .ToListAsync();

        return items.Select(ToDto).ToList();
    }

    public async Task<int> GetUnreadCountAsync(int supplierId)
    {
        return await db.SupplierNotifications
            .CountAsync(n =>
                n.SupplierId == supplierId &&
                !n.IsRead);
    }

    public async Task<bool> MarkAsReadAsync(int id, int supplierId)
    {
        var notification = await db.SupplierNotifications
            .FirstOrDefaultAsync(n =>
                n.Id == id &&
                n.SupplierId == supplierId);

        if (notification is null)
            return false;

        notification.IsRead = true;
        await db.SaveChangesAsync();

        return true;
    }

    private static NotificationResponseDto ToDto(
        SupplierNotification n) => new()
    {
        Id = n.Id,
        SupplierId = n.SupplierId,
        SupplyRequestId = n.SupplyRequestId,
        Message = n.Message,
        IsRead = n.IsRead,
        CreatedAt = n.CreatedAt
    };
}