using Co2Monitor.Application.Interfaces;
using Co2Monitor.Domain.Enums;
using Co2Monitor.Shared.Dtos;
using Microsoft.AspNetCore.Mvc;

namespace Co2Monitor.WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MeasurementsController(IMeasurementService service) : ControllerBase
{
    [HttpPost]
    public async Task<ActionResult<MeasurementDto>> Calculate(CreateMeasurementDto dto) => await service.CalculateAsync(dto);

    [HttpGet]
    public async Task<ActionResult<List<MeasurementDto>>> History(
        [FromQuery] int? roomId, [FromQuery] Co2Level? level, [FromQuery] DateTime? from, [FromQuery] DateTime? to)
        => await service.GetHistoryAsync(roomId, level, from, to);

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        await service.DeleteAsync(id);
        return NoContent();
    }
}