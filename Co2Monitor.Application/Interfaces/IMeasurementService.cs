using Co2Monitor.Domain.Enums;
using Co2Monitor.Shared.Dtos;

namespace Co2Monitor.Application.Interfaces;

public interface IMeasurementService
{
    Task<MeasurementDto> CalculateAsync(CreateMeasurementDto dto);
    Task<List<MeasurementDto>> GetHistoryAsync(int? roomId, Co2Level? level, DateTime? from, DateTime? to);
    Task DeleteAsync(int id);
}