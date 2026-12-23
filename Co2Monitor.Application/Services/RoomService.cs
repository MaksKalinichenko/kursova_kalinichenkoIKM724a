using AutoMapper;
using Co2Monitor.Application.Exceptions;
using Co2Monitor.Application.Interfaces;
using Co2Monitor.Domain.Entities;
using Co2Monitor.Shared.Dtos;

namespace Co2Monitor.Application.Services;

public class RoomService(IRoomRepository rooms, IMapper mapper) : IRoomService
{
    public async Task<List<RoomDto>> GetAllAsync() => mapper.Map<List<RoomDto>>(await rooms.GetAllAsync());

    public async Task<RoomDto> GetByIdAsync(int id) => mapper.Map<RoomDto>(await GetOrThrowAsync(id));

    public async Task<RoomDto> CreateAsync(RoomEditDto dto)
    {
        ValidateThresholds(dto);
        var entity = mapper.Map<Room>(dto);
        await rooms.AddAsync(entity);
        return mapper.Map<RoomDto>(entity);
    }

    public async Task<RoomDto> UpdateAsync(int id, RoomEditDto dto)
    {
        ValidateThresholds(dto);
        var entity = await GetOrThrowAsync(id);
        mapper.Map(dto, entity);
        await rooms.UpdateAsync(entity);
        return mapper.Map<RoomDto>(entity);
    }

    public async Task DeleteAsync(int id) => await rooms.DeleteAsync(await GetOrThrowAsync(id));

    private async Task<Room> GetOrThrowAsync(int id) =>
        await rooms.GetByIdAsync(id) ?? throw new NotFoundException($"Приміщення з Id={id} не знайдено.");

    private static void ValidateThresholds(RoomEditDto dto)
    {
        if (dto.VentilateThresholdPpm >= dto.DangerThresholdPpm)
            throw new ArgumentException("Поріг «провітрити» має бути меншим за поріг «небезпечно».");
    }
}