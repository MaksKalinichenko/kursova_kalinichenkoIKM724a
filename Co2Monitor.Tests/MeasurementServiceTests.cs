using AutoMapper;
using Co2Monitor.Application.Exceptions;
using Co2Monitor.Application.Interfaces;
using Co2Monitor.Application.Mapping;
using Co2Monitor.Application.Services;
using Co2Monitor.Domain.Entities;
using Co2Monitor.Domain.Enums;
using Co2Monitor.Shared.Dtos;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Xunit;

namespace Co2Monitor.Tests;

public class MeasurementServiceTests
{
    private readonly Mock<IMeasurementRepository> _measurements = new();
    private readonly Mock<IRoomRepository> _rooms = new();
    private readonly MeasurementService _sut;

    public MeasurementServiceTests()
    {
        var mapper = new MapperConfiguration(c => c.AddProfile<MappingProfile>()).CreateMapper();
        _sut = new MeasurementService(_measurements.Object, _rooms.Object, new Co2AnalysisService(), mapper, TimeProvider.System);
    }

    [Fact]
    public async Task Calculate_SavesMeasurementAndReturnsDto()
    {
        _rooms.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(new Room { Id = 1, Name = "Офіс", VentilateThresholdPpm = 800, DangerThresholdPpm = 1500 });

        var dto = await _sut.CalculateAsync(new CreateMeasurementDto { RoomId = 1, Ppm = 900 });

        Assert.Equal(Co2Level.Ventilate, dto.Level);
        Assert.Equal("Офіс", dto.RoomName);
        _measurements.Verify(m => m.AddAsync(It.Is<Co2Measurement>(x => x.Ppm == 900 && x.RoomId == 1)), Times.Once);
    }

    [Fact]
    public async Task Calculate_UnknownRoom_ThrowsNotFound()
    {
        _rooms.Setup(r => r.GetByIdAsync(It.IsAny<int>())).ReturnsAsync((Room?)null);
        await Assert.ThrowsAsync<NotFoundException>(() => _sut.CalculateAsync(new CreateMeasurementDto { RoomId = 5, Ppm = 500 }));
        _measurements.Verify(m => m.AddAsync(It.IsAny<Co2Measurement>()), Times.Never);
    }

    [Fact]
    public async Task Calculate_MissingPpm_ThrowsArgumentException()
    {
        _rooms.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(new Room { Id = 1, Name = "A" });
        await Assert.ThrowsAsync<ArgumentException>(() => _sut.CalculateAsync(new CreateMeasurementDto { RoomId = 1, Ppm = null }));
    }

    [Fact]
    public async Task GetHistory_PassesFilterAndMaps()
    {
        _measurements.Setup(m => m.GetAsync(1, Co2Level.Dangerous, null, null))
            .ReturnsAsync(new List<Co2Measurement> { new() { Id = 7, RoomId = 1, Room = new Room { Name = "A" }, Ppm = 2500, Level = Co2Level.Dangerous } });

        var list = await _sut.GetHistoryAsync(1, Co2Level.Dangerous, null, null);

        Assert.Single(list);
        Assert.Equal(7, list[0].Id);
    }

    [Fact]
    public async Task Delete_Existing_CallsRepository()
    {
        var entity = new Co2Measurement { Id = 3 };
        _measurements.Setup(m => m.GetByIdAsync(3)).ReturnsAsync(entity);
        await _sut.DeleteAsync(3);
        _measurements.Verify(m => m.DeleteAsync(entity), Times.Once);
    }

    [Fact]
    public async Task Delete_Missing_ThrowsNotFound()
    {
        _measurements.Setup(m => m.GetByIdAsync(99)).ReturnsAsync((Co2Measurement?)null);
        await Assert.ThrowsAsync<NotFoundException>(() => _sut.DeleteAsync(99));
    }
}