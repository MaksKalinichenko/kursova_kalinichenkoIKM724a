using Co2Monitor.Shared.Dtos;

namespace Co2Monitor.Application.Interfaces;

public interface IRoomService
{
    Task<List<RoomDto>> GetAllAsync();
    Task<RoomDto> GetByIdAsync(int id);
    Task<RoomDto> CreateAsync(RoomEditDto dto);
    Task<RoomDto> UpdateAsync(int id, RoomEditDto dto);
    Task DeleteAsync(int id);
}