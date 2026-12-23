using AutoMapper;
using Co2Monitor.Domain.Entities;
using Co2Monitor.Shared.Dtos;

namespace Co2Monitor.Application.Mapping;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<Room, RoomDto>();
        CreateMap<RoomEditDto, Room>()
            .ForMember(d => d.Id, o => o.Ignore())
            .ForMember(d => d.Measurements, o => o.Ignore());

        CreateMap<Co2Measurement, MeasurementDto>();
    }
}