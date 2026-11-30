using CoworkingManagement.Application.Common;
using CoworkingManagement.Application.DTOs.Zones;
using CoworkingManagement.Application.Services;
using CoworkingManagement.Domain.Entities;
using CoworkingManagement.Domain.Enums;
using CoworkingManagement.Domain.Interfaces;
using FluentAssertions;
using Moq;
using Xunit;

namespace CoworkingManagement.Tests;

public class ZoneServiceTests
{
    private readonly Mock<IZoneRepository> _zoneRepoMock = new();
    private readonly Mock<ILocationRepository> _locationRepoMock = new();
    private readonly ZoneService _service;

    public ZoneServiceTests()
    {
        _service = new ZoneService(_zoneRepoMock.Object, _locationRepoMock.Object);
    }

    [Fact]
    public async Task GetByIdAsync_WhenZoneExists_ReturnsZoneDto()
    {
        var location = new Location { Id = Guid.NewGuid(), Name = "Hub" };
        var zone = new Zone
        {
            Id = Guid.NewGuid(), Name = "Desk A",
            Type = ZoneType.Workspace, IsAvailable = true,
            Capacity = 10, Location = location, LocationId = location.Id
        };
        _zoneRepoMock.Setup(r => r.GetByIdAsync(zone.Id)).ReturnsAsync(zone);

        var result = await _service.GetByIdAsync(zone.Id);

        result.IsSuccess.Should().BeTrue();
        result.Value!.Id.Should().Be(zone.Id);
        result.Value.Name.Should().Be("Desk A");
        result.Value.Type.Should().Be(ZoneType.Workspace);
    }

    [Fact]
    public async Task GetByIdAsync_WhenZoneNotFound_ReturnsNotFoundError()
    {
        _zoneRepoMock.Setup(r => r.GetByIdAsync(It.IsAny<Guid>()))
            .ReturnsAsync((Zone?)null);

        var result = await _service.GetByIdAsync(Guid.NewGuid());

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Be(AppErrors.Zone.NotFound);
    }

    [Fact]
    public async Task CreateAsync_WhenLocationNotFound_ReturnsLocationNotFoundError()
    {
        _locationRepoMock.Setup(r => r.GetByIdAsync(It.IsAny<Guid>()))
            .ReturnsAsync((Location?)null);

        var request = new CreateZoneRequest(Guid.NewGuid(), "Zone A", ZoneType.Workspace, 10);

        var result = await _service.CreateAsync(request);

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Be(AppErrors.Zone.LocationNotFound);
    }

    [Fact]
    public async Task CreateAsync_WhenLocationExists_ReturnsCreatedZone()
    {
        var locationId = Guid.NewGuid();
        var location = new Location
        {
            Id = locationId, Name = "Hub",
            Address = "Addr", Description = "Desc"
        };
        _locationRepoMock.Setup(r => r.GetByIdAsync(locationId)).ReturnsAsync(location);
        _zoneRepoMock.Setup(r => r.AddAsync(It.IsAny<Zone>())).Returns(Task.CompletedTask);

        var request = new CreateZoneRequest(locationId, "Zone A", ZoneType.MeetingRoom, 8);

        var result = await _service.CreateAsync(request);

        result.IsSuccess.Should().BeTrue();
        result.Value!.Name.Should().Be("Zone A");
        result.Value.Type.Should().Be(ZoneType.MeetingRoom);
        result.Value.Capacity.Should().Be(8);
        result.Value.IsAvailable.Should().BeTrue();
    }

    [Fact]
    public async Task GetAllAsync_FilterByType_ReturnsOnlyMatchingZones()
    {
        var locationId = Guid.NewGuid();
        var location = new Location { Id = locationId, Name = "Hub" };
        var zones = new List<Zone>
        {
            new() { Id = Guid.NewGuid(), Name = "WS1", Type = ZoneType.Workspace, Location = location, LocationId = locationId, IsAvailable = true, Capacity = 10 },
            new() { Id = Guid.NewGuid(), Name = "MR1", Type = ZoneType.MeetingRoom, Location = location, LocationId = locationId, IsAvailable = true, Capacity = 8 },
            new() { Id = Guid.NewGuid(), Name = "WS2", Type = ZoneType.Workspace, Location = location, LocationId = locationId, IsAvailable = false, Capacity = 5 }
        };
        _zoneRepoMock.Setup(r => r.GetAllAsync()).ReturnsAsync(zones);

        var result = await _service.GetAllAsync(new ZoneFilterRequest(null, ZoneType.Workspace, null));

        result.IsSuccess.Should().BeTrue();
        result.Value!.Should().HaveCount(2);
        result.Value!.All(z => z.Type == ZoneType.Workspace).Should().BeTrue();
    }

    [Fact]
    public async Task GetAllAsync_FilterByAvailability_ReturnsOnlyAvailable()
    {
        var locationId = Guid.NewGuid();
        var location = new Location { Id = locationId, Name = "Hub" };
        var zones = new List<Zone>
        {
            new() { Id = Guid.NewGuid(), Name = "WS1", Type = ZoneType.Workspace, Location = location, LocationId = locationId, IsAvailable = true, Capacity = 10 },
            new() { Id = Guid.NewGuid(), Name = "WS2", Type = ZoneType.Workspace, Location = location, LocationId = locationId, IsAvailable = false, Capacity = 5 }
        };
        _zoneRepoMock.Setup(r => r.GetAllAsync()).ReturnsAsync(zones);

        var result = await _service.GetAllAsync(new ZoneFilterRequest(null, null, true));

        result.IsSuccess.Should().BeTrue();
        result.Value!.Should().HaveCount(1);
        result.Value!.First().IsAvailable.Should().BeTrue();
    }

    [Fact]
    public async Task DeleteAsync_WhenZoneNotFound_ReturnsNotFoundError()
    {
        _zoneRepoMock.Setup(r => r.GetByIdAsync(It.IsAny<Guid>()))
            .ReturnsAsync((Zone?)null);

        var result = await _service.DeleteAsync(Guid.NewGuid());

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Be(AppErrors.Zone.NotFound);
    }

    [Fact]
    public async Task UpdateAsync_WhenZoneNotFound_ReturnsNotFoundError()
    {
        _zoneRepoMock.Setup(r => r.GetByIdAsync(It.IsAny<Guid>()))
            .ReturnsAsync((Zone?)null);

        var result = await _service.UpdateAsync(Guid.NewGuid(), new UpdateZoneRequest("New Name", 5, true));

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Be(AppErrors.Zone.NotFound);
    }
}
