using SupplierApi.DTOs;

namespace SupplierApi.IServices;

public interface INotificationService
{
    Task<NotificationResponseDto> CreateAsync(CreateNotificationDto dto);

    Task<List<NotificationResponseDto>> GetMineAsync(int supplierId);

    Task<int> GetUnreadCountAsync(int supplierId);

    Task<bool> MarkAsReadAsync(int id, int supplierId);
}