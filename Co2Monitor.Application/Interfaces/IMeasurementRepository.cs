using Co2Monitor.Domain.Entities;
using Co2Monitor.Domain.Enums;

namespace Co2Monitor.Application.Interfaces;

public interface IMeasurementRepository
{
    Task<List<Co2Measurement>> GetAsync(int? roomId, Co2Level? level, DateTime? from, DateTime? to);
    Task<Co2Measurement?> GetByIdAsync(int id);
    Task AddAsync(Co2Measurement measurement);
    Task DeleteAsync(Co2Measurement measurement);
}