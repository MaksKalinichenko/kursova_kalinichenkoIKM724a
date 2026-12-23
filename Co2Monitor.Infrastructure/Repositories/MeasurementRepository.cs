using Co2Monitor.Application.Interfaces;
using Co2Monitor.Domain.Entities;
using Co2Monitor.Domain.Enums;
using Co2Monitor.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Co2Monitor.Infrastructure.Repositories;

public class MeasurementRepository(AppDbContext db) : IMeasurementRepository
{
    public Task<List<Co2Measurement>> GetAsync(int? roomId, Co2Level? level, DateTime? from, DateTime? to)
    {
        var q = db.Measurements.AsNoTracking().Include(m => m.Room).AsQueryable();
        if (roomId.HasValue) q = q.Where(m => m.RoomId == roomId);
        if (level.HasValue) q = q.Where(m => m.Level == level);
        if (from.HasValue) q = q.Where(m => m.MeasuredAt >= from);
        if (to.HasValue) q = q.Where(m => m.MeasuredAt <= to);
        return q.OrderByDescending(m => m.MeasuredAt).ToListAsync();
    }

    public Task<Co2Measurement?> GetByIdAsync(int id) => db.Measurements.FirstOrDefaultAsync(m => m.Id == id);

    public async Task AddAsync(Co2Measurement m) { db.Measurements.Add(m); await db.SaveChangesAsync(); }
    public async Task DeleteAsync(Co2Measurement m) { db.Measurements.Remove(m); await db.SaveChangesAsync(); }
}