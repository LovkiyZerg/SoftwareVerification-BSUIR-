using CoworkingManagement.Application.Common;
using CoworkingManagement.Application.DTOs.Locations;
using CoworkingManagement.Application.Services;
using CoworkingManagement.Domain.Entities;
using CoworkingManagement.Domain.Enums;
using CoworkingManagement.Domain.Interfaces;
using FluentAssertions;
using Moq;
using Xunit;

namespace CoworkingManagement.Tests;

public class LocationServiceTests
{
    private readonly Mock<ILocationRepository> _locationRepoMock = new();
    private readonly Mock<IZoneRepository> _zoneRepoMock = new();
    private readonly Mock<IBookingRepository> _bookingRepoMock = new();
    private readonly LocationService _service;

    public LocationServiceTests()
    {
        _service = new LocationService(
            _locationRepoMock.Object,
            _zoneRepoMock.Object,
            _bookingRepoMock.Object);
    }

    [Fact]
    public async Task GetByIdAsync_WhenNotFound_ReturnsNotFoundError()
    {
        _locationRepoMock.Setup(r => r.GetByIdAsync(It.IsAny<Guid>()))
            .ReturnsAsync((Location?)null);

        var result = await _service.GetByIdAsync(Guid.NewGuid());

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Be(AppErrors.Location.NotFound);
    }

    [Fact]
    public async Task GetByIdAsync_WhenExists_ReturnsLocationDto()
    {
        var location = new Location
        {
            Id = Guid.NewGuid(), Name = "Hub",
            Address = "123 St", Description = "Desc",
            Zones = new List<Zone>()
        };
        _locationRepoMock.Setup(r => r.GetByIdAsync(location.Id)).ReturnsAsync(location);

        var result = await _service.GetByIdAsync(location.Id);

        result.IsSuccess.Should().BeTrue();
        result.Value!.Name.Should().Be("Hub");
        result.Value.TotalZones.Should().Be(0);
    }

    [Fact]
    public async Task CreateAsync_ReturnsCreatedLocation()
    {
        _locationRepoMock.Setup(r => r.AddAsync(It.IsAny<Location>()))
            .Returns(Task.CompletedTask);

        var request = new CreateLocationRequest("New Hub", "456 Ave", "Great place");

        var result = await _service.CreateAsync(request);

        result.IsSuccess.Should().BeTrue();
        result.Value!.Name.Should().Be("New Hub");
        result.Value.Address.Should().Be("456 Ave");
        result.Value.TotalZones.Should().Be(0);
    }

    [Fact]
    public async Task DeleteAsync_WhenNotFound_ReturnsNotFoundError()
    {
        _locationRepoMock.Setup(r => r.GetByIdAsync(It.IsAny<Guid>()))
            .ReturnsAsync((Location?)null);

        var result = await _service.DeleteAsync(Guid.NewGuid());

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Be(AppErrors.Location.NotFound);
    }

    [Fact]
    public async Task GetLoadAsync_WithCurrentBookings_ReturnsCorrectOccupancy()
    {
        var locationId = Guid.NewGuid();
        var zoneId = Guid.NewGuid();
        var now = DateTime.UtcNow;

        var location = new Location
        {
            Id = locationId, Name = "Hub",
            Address = "Addr", Description = "Desc"
        };
        var zone = new Zone
        {
            Id = zoneId, Name = "Zone1", Type = ZoneType.Workspace,
            Capacity = 10, LocationId = locationId
        };
        var activeBooking = new Booking
        {
            Id = Guid.NewGuid(), ZoneId = zoneId,
            StartTime = now.AddHours(-1),
            EndTime = now.AddHours(2),
            Status = BookingStatus.Active
        };

        _locationRepoMock.Setup(r => r.GetByIdAsync(locationId)).ReturnsAsync(location);
        _zoneRepoMock.Setup(r => r.GetByLocationIdAsync(locationId))
            .ReturnsAsync(new[] { zone });
        _bookingRepoMock.Setup(r => r.GetByZoneIdAsync(zoneId))
            .ReturnsAsync(new[] { activeBooking });

        var result = await _service.GetLoadAsync(locationId);

        result.IsSuccess.Should().BeTrue();
        result.Value!.TotalZones.Should().Be(1);
        result.Value!.OccupiedZones.Should().Be(1);
        result.Value!.Zones.First().IsCurrentlyOccupied.Should().BeTrue();
    }

    [Fact]
    public async Task GetLoadAsync_WithNoActiveBookings_ReturnsZeroOccupied()
    {
        var locationId = Guid.NewGuid();
        var zoneId = Guid.NewGuid();
        var now = DateTime.UtcNow;

        var location = new Location
        {
            Id = locationId, Name = "Hub",
            Address = "Addr", Description = "Desc"
        };
        var zone = new Zone
        {
            Id = zoneId, Name = "Zone1", Type = ZoneType.Workspace,
            Capacity = 10, LocationId = locationId
        };
        var pastBooking = new Booking
        {
            Id = Guid.NewGuid(), ZoneId = zoneId,
            StartTime = now.AddHours(-3),
            EndTime = now.AddHours(-1),
            Status = BookingStatus.Completed
        };

        _locationRepoMock.Setup(r => r.GetByIdAsync(locationId)).ReturnsAsync(location);
        _zoneRepoMock.Setup(r => r.GetByLocationIdAsync(locationId))
            .ReturnsAsync(new[] { zone });
        _bookingRepoMock.Setup(r => r.GetByZoneIdAsync(zoneId))
            .ReturnsAsync(new[] { pastBooking });

        var result = await _service.GetLoadAsync(locationId);

        result.IsSuccess.Should().BeTrue();
        result.Value!.OccupiedZones.Should().Be(0);
        result.Value!.Zones.First().IsCurrentlyOccupied.Should().BeFalse();
    }
}
