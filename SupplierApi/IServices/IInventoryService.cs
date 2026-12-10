using SupplierApi.DTOs;

namespace SupplierApi.IServices;

public interface IInventoryService
{
    Task<List<InventoryItemResponseDto>> GetMineAsync(int supplierId);
    Task<InventoryItemResponseDto?> GetByIdAsync(int id, int supplierId);
    Task<InventoryItemResponseDto> CreateAsync(int supplierId, InventoryItemDto dto);
    Task<InventoryItemResponseDto?> UpdateAsync(int id, int supplierId, InventoryItemDto dto);
    Task<bool> DeleteAsync(int id, int supplierId);
}