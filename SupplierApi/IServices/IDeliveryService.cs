using SupplierApi.DTOs;

namespace SupplierApi.IServices;

public interface IDeliveryService
{
    Task<List<DeliveryResponseDto>> GetMineAsync(int supplierId);
    Task<(DeliveryResponseDto? Delivery, string? Error)> SetStatusAsync(int id, int supplierId, string status);
    Task<DeliveryResponseDto?> GetByRequestAsync(int supplyRequestId);
}