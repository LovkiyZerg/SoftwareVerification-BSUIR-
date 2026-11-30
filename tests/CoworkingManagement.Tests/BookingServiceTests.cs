using CoworkingManagement.Application.Common;
using CoworkingManagement.Application.DTOs.Bookings;
using CoworkingManagement.Application.Services;
using CoworkingManagement.Application.Services.Calculators;
using CoworkingManagement.Domain.Entities;
using CoworkingManagement.Domain.Enums;
using CoworkingManagement.Domain.Interfaces;
using FluentAssertions;
using Moq;
using Xunit;

namespace CoworkingManagement.Tests;

public class BookingServiceTests
{
    private readonly Mock<IBookingRepository> _bookingRepoMock = new();
    private readonly Mock<IZoneRepository> _zoneRepoMock = new();
    private readonly Mock<ITariffRepository> _tariffRepoMock = new();
    private readonly BookingService _service;

    public BookingServiceTests()
    {
        var calculators = new List<ITariffCalculator>
        {
            new HourlyTariffCalculator(),
            new DailyTariffCalculator(),
            new MonthlyTariffCalculator()
        };
        _service = new BookingService(
            _bookingRepoMock.Object,
            _zoneRepoMock.Object,
            _tariffRepoMock.Object,
            calculators);
    }

    [Fact]
    public async Task CreateAsync_WhenStartEqualsEnd_ReturnsInvalidTimeRangeError()
    {
        var time = DateTime.UtcNow.AddHours(2);
        var request = new CreateBookingRequest(Guid.NewGuid(), time, time, TariffType.Hourly);

        var result = await _service.CreateAsync(Guid.NewGuid(), request);

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Be(AppErrors.Booking.InvalidTimeRange);
    }

    [Fact]
    public async Task CreateAsync_WhenStartAfterEnd_ReturnsInvalidTimeRangeError()
    {
        var request = new CreateBookingRequest(
            Guid.NewGuid(),
            DateTime.UtcNow.AddHours(5),
            DateTime.UtcNow.AddHours(1),
            TariffType.Hourly);

        var result = await _service.CreateAsync(Guid.NewGuid(), request);

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Be(AppErrors.Booking.InvalidTimeRange);
    }

    [Fact]
    public async Task CreateAsync_WhenStartInPast_ReturnsPastStartTimeError()
    {
        var request = new CreateBookingRequest(
            Guid.NewGuid(),
            DateTime.UtcNow.AddHours(-1),
            DateTime.UtcNow.AddHours(1),
            TariffType.Hourly);

        var result = await _service.CreateAsync(Guid.NewGuid(), request);

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Be(AppErrors.Booking.PastStartTime);
    }

    [Fact]
    public async Task CreateAsync_WhenZoneNotFound_ReturnsZoneNotFoundError()
    {
        _zoneRepoMock.Setup(r => r.GetByIdAsync(It.IsAny<Guid>()))
            .ReturnsAsync((Zone?)null);

        var request = new CreateBookingRequest(
            Guid.NewGuid(),
            DateTime.UtcNow.AddHours(1),
            DateTime.UtcNow.AddHours(3),
            TariffType.Hourly);

        var result = await _service.CreateAsync(Guid.NewGuid(), request);

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Be(AppErrors.Zone.NotFound);
    }

    [Fact]
    public async Task CreateAsync_WhenZoneNotAvailable_ReturnsNotAvailableError()
    {
        var zone = new Zone
        {
            Id = Guid.NewGuid(), Name = "Zone", Type = ZoneType.Workspace,
            IsAvailable = false, LocationId = Guid.NewGuid()
        };
        _zoneRepoMock.Setup(r => r.GetByIdAsync(zone.Id)).ReturnsAsync(zone);

        var request = new CreateBookingRequest(
            zone.Id,
            DateTime.UtcNow.AddHours(1),
            DateTime.UtcNow.AddHours(3),
            TariffType.Hourly);

        var result = await _service.CreateAsync(Guid.NewGuid(), request);

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Be(AppErrors.Zone.NotAvailable);
    }

    [Fact]
    public async Task CreateAsync_WhenOverlapExists_ReturnsTimeOverlapError()
    {
        var zoneId = Guid.NewGuid();
        var zone = new Zone
        {
            Id = zoneId, Name = "Zone", Type = ZoneType.Workspace,
            IsAvailable = true, LocationId = Guid.NewGuid()
        };
        var tariff = new Tariff
        {
            Id = Guid.NewGuid(), ZoneType = ZoneType.Workspace,
            HourlyRate = 5m, DailyRate = 30m, MonthlyRate = 500m
        };
        var existing = new Booking
        {
            Id = Guid.NewGuid(), ZoneId = zoneId,
            StartTime = DateTime.UtcNow.AddHours(1),
            EndTime = DateTime.UtcNow.AddHours(4),
            Status = BookingStatus.Active
        };

        _zoneRepoMock.Setup(r => r.GetByIdAsync(zoneId)).ReturnsAsync(zone);
        _bookingRepoMock.Setup(r => r.GetByZoneIdAsync(zoneId)).ReturnsAsync(new[] { existing });
        _tariffRepoMock.Setup(r => r.GetByZoneTypeAsync(ZoneType.Workspace)).ReturnsAsync(tariff);

        var request = new CreateBookingRequest(
            zoneId,
            DateTime.UtcNow.AddHours(2),
            DateTime.UtcNow.AddHours(5),
            TariffType.Hourly);

        var result = await _service.CreateAsync(Guid.NewGuid(), request);

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Be(AppErrors.Booking.TimeOverlap);
    }

    [Fact]
    public async Task CreateAsync_WhenNoOverlap_CreatesBookingWithCorrectCost()
    {
        var zoneId = Guid.NewGuid();
        var userId = Guid.NewGuid();
        var zone = new Zone
        {
            Id = zoneId, Name = "Zone", Type = ZoneType.Workspace,
            IsAvailable = true, LocationId = Guid.NewGuid()
        };
        var tariff = new Tariff
        {
            Id = Guid.NewGuid(), ZoneType = ZoneType.Workspace,
            HourlyRate = 10m, DailyRate = 60m, MonthlyRate = 1200m
        };

        _zoneRepoMock.Setup(r => r.GetByIdAsync(zoneId)).ReturnsAsync(zone);
        _bookingRepoMock.Setup(r => r.GetByZoneIdAsync(zoneId)).ReturnsAsync(Array.Empty<Booking>());
        _tariffRepoMock.Setup(r => r.GetByZoneTypeAsync(ZoneType.Workspace)).ReturnsAsync(tariff);
        _bookingRepoMock.Setup(r => r.AddAsync(It.IsAny<Booking>())).Returns(Task.CompletedTask);

        var start = DateTime.UtcNow.AddHours(1);
        var end = start.AddHours(2);
        var request = new CreateBookingRequest(zoneId, start, end, TariffType.Hourly);

        var result = await _service.CreateAsync(userId, request);

        result.IsSuccess.Should().BeTrue();
        result.Value!.TotalCost.Should().Be(20m);
        result.Value.ZoneId.Should().Be(zoneId);
        result.Value.UserId.Should().Be(userId);
    }

    [Fact]
    public async Task CancelAsync_WhenBookingNotFound_ReturnsNotFoundError()
    {
        _bookingRepoMock.Setup(r => r.GetByIdAsync(It.IsAny<Guid>()))
            .ReturnsAsync((Booking?)null);

        var result = await _service.CancelAsync(Guid.NewGuid(), Guid.NewGuid(), false);

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Be(AppErrors.Booking.NotFound);
    }

    [Fact]
    public async Task CancelAsync_WhenUserDoesNotOwnBooking_ReturnsAccessDeniedError()
    {
        var booking = new Booking
        {
            Id = Guid.NewGuid(), UserId = Guid.NewGuid(), Status = BookingStatus.Active
        };
        _bookingRepoMock.Setup(r => r.GetByIdAsync(booking.Id)).ReturnsAsync(booking);

        var result = await _service.CancelAsync(booking.Id, Guid.NewGuid(), false);

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Be(AppErrors.Booking.AccessDenied);
    }

    [Fact]
    public async Task CancelAsync_WhenAdminCancelsAnyBooking_Succeeds()
    {
        var ownerId = Guid.NewGuid();
        var adminId = Guid.NewGuid();
        var booking = new Booking
        {
            Id = Guid.NewGuid(), UserId = ownerId, Status = BookingStatus.Active
        };
        _bookingRepoMock.Setup(r => r.GetByIdAsync(booking.Id)).ReturnsAsync(booking);
        _bookingRepoMock.Setup(r => r.UpdateAsync(It.IsAny<Booking>())).Returns(Task.CompletedTask);

        var result = await _service.CancelAsync(booking.Id, adminId, isAdmin: true);

        result.IsSuccess.Should().BeTrue();
        booking.Status.Should().Be(BookingStatus.Cancelled);
    }

    [Fact]
    public async Task CreateAsync_AdjacentBookings_DoNotOverlap()
    {
        var zoneId = Guid.NewGuid();
        var zone = new Zone
        {
            Id = zoneId, Name = "Zone", Type = ZoneType.Workspace,
            IsAvailable = true, LocationId = Guid.NewGuid()
        };
        var tariff = new Tariff
        {
            Id = Guid.NewGuid(), ZoneType = ZoneType.Workspace,
            HourlyRate = 10m, DailyRate = 60m, MonthlyRate = 1200m
        };
        var existing = new Booking
        {
            Id = Guid.NewGuid(), ZoneId = zoneId,
            StartTime = DateTime.UtcNow.AddHours(1),
            EndTime = DateTime.UtcNow.AddHours(3),
            Status = BookingStatus.Active
        };

        _zoneRepoMock.Setup(r => r.GetByIdAsync(zoneId)).ReturnsAsync(zone);
        _bookingRepoMock.Setup(r => r.GetByZoneIdAsync(zoneId)).ReturnsAsync(new[] { existing });
        _tariffRepoMock.Setup(r => r.GetByZoneTypeAsync(ZoneType.Workspace)).ReturnsAsync(tariff);
        _bookingRepoMock.Setup(r => r.AddAsync(It.IsAny<Booking>())).Returns(Task.CompletedTask);

        var request = new CreateBookingRequest(
            zoneId,
            DateTime.UtcNow.AddHours(3),
            DateTime.UtcNow.AddHours(5),
            TariffType.Hourly);

        var result = await _service.CreateAsync(Guid.NewGuid(), request);

        result.IsSuccess.Should().BeTrue();
    }
}
