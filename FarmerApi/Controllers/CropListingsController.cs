using FarmerApi.DTOs;
using FarmerApi.IServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FarmerApi.Controllers;

[ApiController]
[Route("api/crop-listings")]
[Authorize] 
public class CropListingsController(ICropListingService service) : ControllerBase
{
    private int FarmerId => int.Parse(User.FindFirst("sub")!.Value);

    [HttpPost]
    [Authorize(Roles = "Farmer")]
    public async Task<ActionResult<CropListingResponseDto>> Create(CreateCropListingDto dto)
    {
        var created = await service.CreateAsync(FarmerId, dto);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    
    [HttpGet]
    public async Task<ActionResult<List<CropListingResponseDto>>> Browse(
        [FromQuery] string? district, [FromQuery] string? cropName)
        => Ok(await service.GetAvailableAsync(district, cropName));

    
    [HttpGet("mine")]
    [Authorize(Roles = "Farmer")]
    public async Task<ActionResult<List<CropListingResponseDto>>> GetMine()
        => Ok(await service.GetByFarmerAsync(FarmerId));

    [HttpGet("{id:int}")]
    public async Task<ActionResult<CropListingResponseDto>> GetById(int id)
    {
        var item = await service.GetByIdAsync(id);
        return item is null ? NotFound() : Ok(item);
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "Farmer")]
    public async Task<ActionResult<CropListingResponseDto>> Update(int id, UpdateCropListingDto dto)
    {
        var updated = await service.UpdateAsync(id, FarmerId, dto);
        return updated is null ? NotFound() : Ok(updated);
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Farmer")]
    public async Task<IActionResult> Delete(int id)
        => await service.DeleteAsync(id, FarmerId) ? NoContent() : NotFound();
}