using FarmerApi.DTOs;

namespace FarmerApi.IServices;

public interface IReportService
{
    Task<PlatformSummaryDto> GetSummaryAsync();
    Task<List<AdminOrderDto>> GetAllOrdersAsync();
}