using FarmerApi.DTOs;

namespace FarmerApi.IServices;

public interface IOrderService
{
    Task<(OrderResponseDto? Order, string? Error)> ConfirmAsync(int farmerId, ConfirmOrderDto dto);
    Task<List<OrderResponseDto>> GetByFarmerAsync(int farmerId);
}