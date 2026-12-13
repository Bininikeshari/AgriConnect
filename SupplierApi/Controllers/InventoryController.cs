using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SupplierApi.DTOs;
using SupplierApi.IServices;

namespace SupplierApi.Controllers;

[ApiController]
[Route("api/inventory")]
[Authorize(Roles = "Supplier")]
public class InventoryController(IInventoryService service) : ControllerBase
{
    
    private int SupplierId => int.Parse(User.FindFirst("sub")!.Value);

    [HttpGet]
    public async Task<ActionResult<List<InventoryItemResponseDto>>> GetMine()
        => Ok(await service.GetMineAsync(SupplierId));

    [HttpGet("{id:int}")]
    public async Task<ActionResult<InventoryItemResponseDto>> GetById(int id)
    {
        var item = await service.GetByIdAsync(id, SupplierId);
        return item is null ? NotFound() : Ok(item);
    }

    [HttpPost]
    public async Task<ActionResult<InventoryItemResponseDto>> Create(InventoryItemDto dto)
    {
        var created = await service.CreateAsync(SupplierId, dto);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<InventoryItemResponseDto>> Update(int id, InventoryItemDto dto)
    {
        var updated = await service.UpdateAsync(id, SupplierId, dto);
        return updated is null ? NotFound() : Ok(updated);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
        => await service.DeleteAsync(id, SupplierId) ? NoContent() : NotFound();
}