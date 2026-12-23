using Co2Monitor.Application.Interfaces;
using Co2Monitor.Shared.Dtos;
using Microsoft.AspNetCore.Mvc;

namespace Co2Monitor.WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RoomsController(IRoomService service) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<RoomDto>>> GetAll() => await service.GetAllAsync();

    [HttpGet("{id:int}")]
    public async Task<ActionResult<RoomDto>> Get(int id) => await service.GetByIdAsync(id);

    [HttpPost]
    public async Task<ActionResult<RoomDto>> Create(RoomEditDto dto)
    {
        var created = await service.CreateAsync(dto);
        return CreatedAtAction(nameof(Get), new { id = created.Id }, created);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<RoomDto>> Update(int id, RoomEditDto dto) => await service.UpdateAsync(id, dto);

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        await service.DeleteAsync(id);
        return NoContent();
    }
}