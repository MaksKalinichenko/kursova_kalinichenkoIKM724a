using Co2Monitor.Application.Interfaces;
using Co2Monitor.Domain.Entities;
using Co2Monitor.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Co2Monitor.Infrastructure.Repositories;

public class RoomRepository(AppDbContext db) : IRoomRepository
{
    public Task<List<Room>> GetAllAsync() => db.Rooms.AsNoTracking().OrderBy(r => r.Name).ToListAsync();
    public Task<Room?> GetByIdAsync(int id) => db.Rooms.FirstOrDefaultAsync(r => r.Id == id);

    public async Task AddAsync(Room room) { db.Rooms.Add(room); await db.SaveChangesAsync(); }
    public async Task UpdateAsync(Room room) { db.Rooms.Update(room); await db.SaveChangesAsync(); }
    public async Task DeleteAsync(Room room) { db.Rooms.Remove(room); await db.SaveChangesAsync(); }
}