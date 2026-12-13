using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OfficerApi.DTOs;
using OfficerApi.IServices;

namespace OfficerApi.Controllers;

[ApiController]
[Route("api/recommendations")]
[Authorize]
public class RecommendationsController(IRecommendationService service) : ControllerBase
{
    private int UserId => int.Parse(User.FindFirst("sub")!.Value);

    [HttpPost]
    [Authorize(Roles = "Officer")]
    public async Task<ActionResult<RecommendationResponseDto>> Create(CreateRecommendationDto dto)
    {
        var (recommendation, error) = await service.CreateAsync(UserId, dto);
        return recommendation is null ? BadRequest(new { message = error }) : Ok(recommendation);
    }

    [HttpGet("mine")]
    [Authorize(Roles = "Officer")]
    public async Task<ActionResult<List<RecommendationResponseDto>>> GetMine()
        => Ok(await service.GetMineAsync(UserId));

    
    [HttpGet("request/{requestId:int}")]
    [Authorize(Roles = "Farmer,Officer,Admin")]
    public async Task<ActionResult<List<RecommendationResponseDto>>> GetByRequest(int requestId)
        => Ok(await service.GetByRequestAsync(requestId));
}