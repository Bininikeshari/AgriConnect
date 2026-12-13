using Microsoft.EntityFrameworkCore;
using SupplierApi.Data;
using SupplierApi.DTOs;
using SupplierApi.Entities;
using SupplierApi.IServices;

namespace SupplierApi.Services;

public class InventoryService(SupplierDbContext db) : IInventoryService
{
    public async Task<List<InventoryItemResponseDto>> GetMineAsync(int supplierId)
    {
        var items = await db.InventoryItems
            .Where(i => i.SupplierId == supplierId)
            .OrderBy(i => i.ItemName)
            .ToListAsync();

        return items.Select(ToDto).ToList();
    }

    public async Task<InventoryItemResponseDto?> GetByIdAsync(int id, int supplierId)
    {
        var item = await FindOwnedAsync(id, supplierId);
        return item is null ? null : ToDto(item);
    }

    public async Task<InventoryItemResponseDto> CreateAsync(int supplierId, InventoryItemDto dto)
    {
        var item = new InventoryItem
        {
            SupplierId = supplierId,
            ItemName = dto.ItemName,
            Category = dto.Category,
            Unit = dto.Unit,
            QuantityAvailable = dto.QuantityAvailable,
            UnitPrice = dto.UnitPrice
        };

        db.InventoryItems.Add(item);
        await db.SaveChangesAsync();
        return ToDto(item);
    }

    public async Task<InventoryItemResponseDto?> UpdateAsync(int id, int supplierId, InventoryItemDto dto)
    {
        var item = await FindOwnedAsync(id, supplierId);
        if (item is null) return null;

        item.ItemName = dto.ItemName;
        item.Category = dto.Category;
        item.Unit = dto.Unit;
        item.QuantityAvailable = dto.QuantityAvailable;
        item.UnitPrice = dto.UnitPrice;
        item.UpdatedAt = DateTime.UtcNow;

        await db.SaveChangesAsync();
        return ToDto(item);
    }

    public async Task<bool> DeleteAsync(int id, int supplierId)
    {
        var item = await FindOwnedAsync(id, supplierId);
        if (item is null) return false;

        db.InventoryItems.Remove(item);
        await db.SaveChangesAsync();
        return true;
    }

    
    private Task<InventoryItem?> FindOwnedAsync(int id, int supplierId)
        => db.InventoryItems.FirstOrDefaultAsync(i => i.Id == id && i.SupplierId == supplierId);

    private static InventoryItemResponseDto ToDto(InventoryItem i) => new()
    {
        Id = i.Id,
        SupplierId = i.SupplierId,
        ItemName = i.ItemName,
        Category = i.Category,
        Unit = i.Unit,
        QuantityAvailable = i.QuantityAvailable,
        UnitPrice = i.UnitPrice,
        UpdatedAt = i.UpdatedAt
    };
}