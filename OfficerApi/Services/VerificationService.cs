using Microsoft.EntityFrameworkCore;
using OfficerApi.Clients;
using OfficerApi.Data;
using OfficerApi.DTOs;
using OfficerApi.Entities;
using OfficerApi.IServices;

namespace OfficerApi.Services;

public class VerificationService(
    OfficerDbContext db,
    FarmerApiClient farmer,
    SupplierApiClient supplier) : IVerificationService
{
    public async Task<(VerificationResponseDto? Verification, string? Error)>
        CreateAsync(int officerId, CreateVerificationDto dto)
    {
        if (await db.Verifications.AnyAsync(
            v => v.SupplyRequestId == dto.SupplyRequestId))
        {
            return (null, "This request has already been reviewed.");
        }

        try
        {
            var request = await farmer.GetRequestAsync(
                dto.SupplyRequestId);

            if (request is null)
                return (null, "Supply request not found.");

            if (request.Status != "Pending")
                return (null, "Only pending requests can be reviewed.");

            var quotations = await supplier.GetQuotationsAsync(
                dto.SupplyRequestId);

            if (!quotations.Any(q =>
                q.Status == "Submitted" &&
                q.StockQuantity >= request.Quantity &&
                q.UnitPrice > 0 &&
                q.DeliveryDays > 0))
            {
                return (null,
                    "This request has no valid supplier quotations to review.");
            }

            
            if (!await farmer.SetStatusAsync(
                dto.SupplyRequestId, dto.Decision))
            {
                return (null,
                    "The farmer service could not update the request (is it still pending?).");
            }
        }
        catch (HttpRequestException)
        {
            return (null,
                "A required service is not reachable. Please try again.");
        }

        var verification = new Verification
        {
            SupplyRequestId = dto.SupplyRequestId,
            OfficerId = officerId,
            Decision = dto.Decision,
            Remarks = dto.Remarks
        };

        db.Verifications.Add(verification);
        await db.SaveChangesAsync();

        return (ToDto(verification), null);
    }

    public async Task<List<VerificationResponseDto>>
        GetMineAsync(int officerId)
    {
        var items = await db.Verifications
            .Where(v => v.OfficerId == officerId)
            .OrderByDescending(v => v.DecidedAt)
            .ToListAsync();

        return items.Select(ToDto).ToList();
    }

    
    public async Task<VerificationResponseDto?>
        GetRejectionAsync(int requestId)
    {
        var verification = await db.Verifications
            .AsNoTracking()
            .FirstOrDefaultAsync(v =>
                v.SupplyRequestId == requestId &&
                v.Decision == "Rejected");

        return verification is null
            ? null
            : ToDto(verification);
    }

    private static VerificationResponseDto ToDto(Verification v) => new()
    {
        Id = v.Id,
        SupplyRequestId = v.SupplyRequestId,
        OfficerId = v.OfficerId,
        Decision = v.Decision,
        Remarks = v.Remarks,
        DecidedAt = v.DecidedAt
    };
}