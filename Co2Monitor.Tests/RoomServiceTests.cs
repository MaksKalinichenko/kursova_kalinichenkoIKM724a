using AutoMapper;
using Co2Monitor.Application.Exceptions;
using Co2Monitor.Application.Interfaces;
using Co2Monitor.Application.Mapping;
using Co2Monitor.Application.Services;
using Co2Monitor.Domain.Entities;
using Co2Monitor.Shared.Dtos;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Xunit;

namespace Co2Monitor.Tests;

public class RoomServiceTests
{
    private readonly Mock<IRoomRepository> _rooms = new();
    private readonly RoomService _sut;

    public RoomServiceTests()
    {
        var mapper = new MapperConfiguration(c => c.AddProfile<MappingProfile>()).CreateMapper();
        _sut = new RoomService(_rooms.Object, mapper);
    }

    [Fact]
    public async Task Create_Valid_AddsRoom()
    {
        var dto = await _sut.CreateAsync(new RoomEditDto { Name = "Лабораторія", VentilateThresholdPpm = 900, DangerThresholdPpm = 1800 });
        Assert.Equal("Лабораторія", dto.Name);
        _rooms.Verify(r => r.AddAsync(It.Is<Room>(x => x.DangerThresholdPpm == 1800)), Times.Once);
    }

    [Fact]
    public async Task Create_InvalidThresholds_Throws() =>
        await Assert.ThrowsAsync<ArgumentException>(() =>
            _sut.CreateAsync(new RoomEditDto { Name = "X", VentilateThresholdPpm = 2000, DangerThresholdPpm = 1000 }));

    [Fact]
    public async Task Update_Existing_UpdatesFields()
    {
        var room = new Room { Id = 1, Name = "Old" };
        _rooms.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(room);

        var dto = await _sut.UpdateAsync(1, new RoomEditDto { Name = "New", VentilateThresholdPpm = 700, DangerThresholdPpm = 1400 });

        Assert.Equal("New", dto.Name);
        Assert.Equal(700, room.VentilateThresholdPpm);
        _rooms.Verify(r => r.UpdateAsync(room), Times.Once);
    }

    [Fact]
    public async Task Update_Missing_ThrowsNotFound()
    {
        _rooms.Setup(r => r.GetByIdAsync(It.IsAny<int>())).ReturnsAsync((Room?)null);
        await Assert.ThrowsAsync<NotFoundException>(() => _sut.UpdateAsync(9, new RoomEditDto { Name = "A" }));
    }

    [Fact]
    public async Task GetAll_ReturnsMappedList()
    {
        _rooms.Setup(r => r.GetAllAsync()).ReturnsAsync(new List<Room> { new() { Id = 1, Name = "A" }, new() { Id = 2, Name = "B" } });
        Assert.Equal(2, (await _sut.GetAllAsync()).Count);
    }

    [Fact]
    public async Task Delete_Existing_CallsRepository()
    {
        var room = new Room { Id = 4, Name = "A" };
        _rooms.Setup(r => r.GetByIdAsync(4)).ReturnsAsync(room);
        await _sut.DeleteAsync(4);
        _rooms.Verify(r => r.DeleteAsync(room), Times.Once);
    }
}