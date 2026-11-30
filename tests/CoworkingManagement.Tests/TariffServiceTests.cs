using CoworkingManagement.Application.Common;
using CoworkingManagement.Application.DTOs.Tariffs;
using CoworkingManagement.Application.Services;
using CoworkingManagement.Application.Services.Calculators;
using CoworkingManagement.Domain.Entities;
using CoworkingManagement.Domain.Enums;
using CoworkingManagement.Domain.Interfaces;
using FluentAssertions;
using Moq;
using Xunit;

namespace CoworkingManagement.Tests;

public class TariffServiceTests
{
    private readonly Mock<ITariffRepository> _tariffRepoMock = new();
    private readonly List<ITariffCalculator> _calculators;
    private readonly TariffService _service;

    public TariffServiceTests()
    {
        _calculators = new List<ITariffCalculator>
        {
            new HourlyTariffCalculator(),
            new DailyTariffCalculator(),
            new MonthlyTariffCalculator()
        };
        _service = new TariffService(_tariffRepoMock.Object, _calculators);
    }

    [Fact]
    public async Task GetAllAsync_ReturnsAllTariffs()
    {
        var tariffs = new List<Tariff>
        {
            new() { Id = Guid.NewGuid(), ZoneType = ZoneType.Workspace,   HourlyRate = 5,  DailyRate = 30,  MonthlyRate = 500  },
            new() { Id = Guid.NewGuid(), ZoneType = ZoneType.MeetingRoom, HourlyRate = 15, DailyRate = 100, MonthlyRate = 1500 }
        };
        _tariffRepoMock.Setup(r => r.GetAllAsync()).ReturnsAsync(tariffs);

        var result = await _service.GetAllAsync();

        result.IsSuccess.Should().BeTrue();
        result.Value!.Should().HaveCount(2);
    }

    [Fact]
    public async Task GetByIdAsync_WhenNotFound_ReturnsNotFoundError()
    {
        _tariffRepoMock.Setup(r => r.GetByIdAsync(It.IsAny<Guid>())).ReturnsAsync((Tariff?)null);

        var result = await _service.GetByIdAsync(Guid.NewGuid());

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Be(AppErrors.Tariff.NotFound);
    }

    [Fact]
    public async Task GetByIdAsync_WhenFound_ReturnsTariffDto()
    {
        var tariff = new Tariff
        {
            Id = Guid.NewGuid(), ZoneType = ZoneType.Office,
            HourlyRate = 25, DailyRate = 150, MonthlyRate = 2500
        };
        _tariffRepoMock.Setup(r => r.GetByIdAsync(tariff.Id)).ReturnsAsync(tariff);

        var result = await _service.GetByIdAsync(tariff.Id);

        result.IsSuccess.Should().BeTrue();
        result.Value!.ZoneType.Should().Be(ZoneType.Office);
        result.Value.HourlyRate.Should().Be(25);
    }

    [Fact]
    public async Task CreateAsync_WhenTariffAlreadyExistsForZoneType_ReturnsAlreadyExistsError()
    {
        var existing = new Tariff { Id = Guid.NewGuid(), ZoneType = ZoneType.Workspace };
        _tariffRepoMock.Setup(r => r.GetByZoneTypeAsync(ZoneType.Workspace)).ReturnsAsync(existing);

        var request = new CreateTariffRequest(ZoneType.Workspace, 5, 30, 500);

        var result = await _service.CreateAsync(request);

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Be(AppErrors.Tariff.AlreadyExists);
    }

    [Fact]
    public async Task CreateAsync_WhenZoneTypeIsFree_CreatesAndReturnsTariff()
    {
        _tariffRepoMock.Setup(r => r.GetByZoneTypeAsync(ZoneType.Workspace)).ReturnsAsync((Tariff?)null);
        _tariffRepoMock.Setup(r => r.AddAsync(It.IsAny<Tariff>())).Returns(Task.CompletedTask);

        var request = new CreateTariffRequest(ZoneType.Workspace, 5, 30, 500);

        var result = await _service.CreateAsync(request);

        result.IsSuccess.Should().BeTrue();
        result.Value!.ZoneType.Should().Be(ZoneType.Workspace);
        result.Value.HourlyRate.Should().Be(5);
        result.Value.DailyRate.Should().Be(30);
        result.Value.MonthlyRate.Should().Be(500);
    }

    [Fact]
    public async Task UpdateAsync_WhenNotFound_ReturnsNotFoundError()
    {
        _tariffRepoMock.Setup(r => r.GetByIdAsync(It.IsAny<Guid>())).ReturnsAsync((Tariff?)null);

        var result = await _service.UpdateAsync(Guid.NewGuid(), new UpdateTariffRequest(10, 60, 1000));

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Be(AppErrors.Tariff.NotFound);
    }

    [Fact]
    public async Task UpdateAsync_WhenFound_UpdatesRatesAndReturnsDto()
    {
        var tariff = new Tariff
        {
            Id = Guid.NewGuid(), ZoneType = ZoneType.Workspace,
            HourlyRate = 5, DailyRate = 30, MonthlyRate = 500
        };
        _tariffRepoMock.Setup(r => r.GetByIdAsync(tariff.Id)).ReturnsAsync(tariff);
        _tariffRepoMock.Setup(r => r.UpdateAsync(It.IsAny<Tariff>())).Returns(Task.CompletedTask);

        var result = await _service.UpdateAsync(tariff.Id, new UpdateTariffRequest(10, 60, 1000));

        result.IsSuccess.Should().BeTrue();
        result.Value!.HourlyRate.Should().Be(10);
        result.Value.DailyRate.Should().Be(60);
        result.Value.MonthlyRate.Should().Be(1000);
    }

    [Fact]
    public async Task DeleteAsync_WhenNotFound_ReturnsNotFoundError()
    {
        _tariffRepoMock.Setup(r => r.GetByIdAsync(It.IsAny<Guid>())).ReturnsAsync((Tariff?)null);

        var result = await _service.DeleteAsync(Guid.NewGuid());

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Be(AppErrors.Tariff.NotFound);
    }

    [Fact]
    public async Task DeleteAsync_WhenFound_Succeeds()
    {
        var tariff = new Tariff { Id = Guid.NewGuid(), ZoneType = ZoneType.Office };
        _tariffRepoMock.Setup(r => r.GetByIdAsync(tariff.Id)).ReturnsAsync(tariff);
        _tariffRepoMock.Setup(r => r.DeleteAsync(tariff.Id)).Returns(Task.CompletedTask);

        var result = await _service.DeleteAsync(tariff.Id);

        result.IsSuccess.Should().BeTrue();
        _tariffRepoMock.Verify(r => r.DeleteAsync(tariff.Id), Times.Once);
    }

    [Fact]
    public async Task CalculateCostAsync_WhenStartAfterEnd_ReturnsInvalidTimeRangeError()
    {
        var now = DateTime.UtcNow;
        var request = new CalculateCostRequest(ZoneType.Workspace, TariffType.Hourly, now.AddHours(5), now.AddHours(1));

        var result = await _service.CalculateCostAsync(request);

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Be(AppErrors.Booking.InvalidTimeRange);
    }

    [Fact]
    public async Task CalculateCostAsync_WhenTariffNotFound_ReturnsTariffNotFoundError()
    {
        _tariffRepoMock.Setup(r => r.GetByZoneTypeAsync(ZoneType.Workspace)).ReturnsAsync((Tariff?)null);

        var now = DateTime.UtcNow;
        var request = new CalculateCostRequest(ZoneType.Workspace, TariffType.Hourly, now, now.AddHours(2));

        var result = await _service.CalculateCostAsync(request);

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Be(AppErrors.Tariff.NotFound);
    }

    [Fact]
    public async Task CalculateCostAsync_HourlyTariff_ReturnsCorrectCost()
    {
        var tariff = new Tariff
        {
            Id = Guid.NewGuid(), ZoneType = ZoneType.Workspace,
            HourlyRate = 10, DailyRate = 60, MonthlyRate = 1200
        };
        _tariffRepoMock.Setup(r => r.GetByZoneTypeAsync(ZoneType.Workspace)).ReturnsAsync(tariff);

        var start = DateTime.UtcNow;
        var request = new CalculateCostRequest(ZoneType.Workspace, TariffType.Hourly, start, start.AddHours(3));

        var result = await _service.CalculateCostAsync(request);

        result.IsSuccess.Should().BeTrue();
        result.Value!.TotalCost.Should().Be(30m);
        result.Value.Description.Should().Contain("30");
    }

    [Fact]
    public async Task CalculateCostAsync_DailyTariff_ReturnsCorrectCost()
    {
        var tariff = new Tariff
        {
            Id = Guid.NewGuid(), ZoneType = ZoneType.MeetingRoom,
            HourlyRate = 15, DailyRate = 80, MonthlyRate = 1500
        };
        _tariffRepoMock.Setup(r => r.GetByZoneTypeAsync(ZoneType.MeetingRoom)).ReturnsAsync(tariff);

        var start = DateTime.UtcNow;
        var request = new CalculateCostRequest(ZoneType.MeetingRoom, TariffType.Daily, start, start.AddDays(2));

        var result = await _service.CalculateCostAsync(request);

        result.IsSuccess.Should().BeTrue();
        result.Value!.TotalCost.Should().Be(160m);
    }

    [Fact]
    public async Task CalculateCostAsync_MonthlyTariff_ReturnsCorrectCost()
    {
        var tariff = new Tariff
        {
            Id = Guid.NewGuid(), ZoneType = ZoneType.Office,
            HourlyRate = 25, DailyRate = 150, MonthlyRate = 2000
        };
        _tariffRepoMock.Setup(r => r.GetByZoneTypeAsync(ZoneType.Office)).ReturnsAsync(tariff);

        var start = DateTime.UtcNow;
        var request = new CalculateCostRequest(ZoneType.Office, TariffType.Monthly, start, start.AddDays(30));

        var result = await _service.CalculateCostAsync(request);

        result.IsSuccess.Should().BeTrue();
        result.Value!.TotalCost.Should().Be(2000m);
    }

    [Fact]
    public async Task CalculateCostAsync_WhenStartEqualsEnd_ReturnsInvalidTimeRangeError()
    {
        var now = DateTime.UtcNow;
        var request = new CalculateCostRequest(ZoneType.Workspace, TariffType.Hourly, now, now);

        var result = await _service.CalculateCostAsync(request);

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Be(AppErrors.Booking.InvalidTimeRange);
    }
}
