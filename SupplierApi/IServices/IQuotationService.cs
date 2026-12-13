using SupplierApi.DTOs;

namespace SupplierApi.IServices;

public interface IQuotationService
{
    Task<(QuotationResponseDto? Quotation, string? Error)> CreateAsync(int supplierId, CreateQuotationDto dto);
    Task<List<QuotationResponseDto>> GetMineAsync(int supplierId);
    Task<List<QuotationResponseDto>> GetByRequestAsync(int requestId);
    Task<QuotationResponseDto?> GetByIdAsync(int id);
    Task<(QuotationResponseDto? Quotation, string? Error)> AcceptAsync(int id);
}