using AutoMapper;
using Co2Monitor.Application.Exceptions;
using Co2Monitor.Application.Interfaces;
using Co2Monitor.Domain.Entities;
using Co2Monitor.Domain.Enums;
using Co2Monitor.Shared.Dtos;

namespace Co2Monitor.Application.Services;

public class MeasurementService(
    IMeasurementRepository measurements,
    IRoomRepository rooms,
    ICo2AnalysisService analysis,
    IMapper mapper,
    TimeProvider clock) : IMeasurementService
{
    public async Task<MeasurementDto> CalculateAsync(CreateMeasurementDto dto)
    {
        var room = await rooms.GetByIdAsync(dto.RoomId)
                   ?? throw new NotFoundException($"Приміщення з Id={dto.RoomId} не знайдено.");
        var ppm = dto.Ppm ?? throw new ArgumentException("Не вказано значення CO2.");

        var result = analysis.Analyze(ppm, room.VentilateThresholdPpm, room.DangerThresholdPpm);

        var entity = new Co2Measurement
        {
            RoomId = room.Id,
            Room = room,
            Ppm = result.Ppm,
            Level = result.Level,
            Recommendation = result.Recommendation,
            MeasuredAt = clock.GetUtcNow().UtcDateTime
        };
        await measurements.AddAsync(entity);
        return mapper.Map<MeasurementDto>(entity);
    }

    public async Task<List<MeasurementDto>> GetHistoryAsync(int? roomId, Co2Level? level, DateTime? from, DateTime? to)
    {
        var items = await measurements.GetAsync(roomId, level, from, to);
        return mapper.Map<List<MeasurementDto>>(items);
    }

    public async Task DeleteAsync(int id)
    {
        var entity = await measurements.GetByIdAsync(id)
                     ?? throw new NotFoundException($"Запис з Id={id} не знайдено.");
        await measurements.DeleteAsync(entity);
    }
}