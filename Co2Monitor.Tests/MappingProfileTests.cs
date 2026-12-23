using AutoMapper;
using Co2Monitor.Application.Mapping;
using Co2Monitor.Domain.Entities;
using Co2Monitor.Domain.Enums;
using Co2Monitor.Shared.Dtos;
using Xunit;

namespace Co2Monitor.Tests;

public class MappingProfileTests
{
    private static MapperConfiguration Config()
    {
        return new MapperConfiguration(c => c.AddProfile<MappingProfile>());
    }

    [Fact]
    public void Configuration_IsValid() => Config().AssertConfigurationIsValid();

    [Fact]
    public void Measurement_MapsRoomName()
    {
        var mapper = Config().CreateMapper();
        var dto = mapper.Map<MeasurementDto>(new Co2Measurement
        {
            Id = 1,
            RoomId = 2,
            Room = new Room { Id = 2, Name = "Клас" },
            Ppm = 1200,
            Level = Co2Level.Ventilate
        });
        Assert.Equal("Клас", dto.RoomName);
        Assert.Equal(1200, dto.Ppm);
    }
}
