using CoworkingManagement.Application.Services.Calculators;
using CoworkingManagement.Domain.Entities;
using CoworkingManagement.Domain.Enums;
using FluentAssertions;
using Xunit;

namespace CoworkingManagement.Tests;

public class TariffCalculatorEdgeTests
{
    private readonly Tariff _tariff = new()
    {
        Id = Guid.NewGuid(),
        ZoneType = ZoneType.MeetingRoom,
        HourlyRate = 20m,
        DailyRate = 100m,
        MonthlyRate = 2000m
    };

    [Fact]
    public void HourlyCalculator_GetDescription_ContainsHours()
    {
        var calc = new HourlyTariffCalculator();
        var start = DateTime.UtcNow;
        var desc = calc.GetDescription(start, start.AddHours(3));
        desc.Should().Contain("3");
    }

    [Fact]
    public void DailyCalculator_GetDescription_ContainsDays()
    {
        var calc = new DailyTariffCalculator();
        var start = DateTime.UtcNow;
        var desc = calc.GetDescription(start, start.AddDays(2));
        desc.Should().Contain("2");
    }

    [Fact]
    public void MonthlyCalculator_GetDescription_ContainsMonths()
    {
        var calc = new MonthlyTariffCalculator();
        var start = DateTime.UtcNow;
        var desc = calc.GetDescription(start, start.AddDays(60));
        desc.Should().Contain("2");
    }

    [Fact]
    public void HourlyCalculator_OneMinute_CeilsToOneHour()
    {
        var calc = new HourlyTariffCalculator();
        var start = DateTime.UtcNow;
        var cost = calc.Calculate(_tariff, start, start.AddMinutes(1));
        cost.Should().Be(20m);
    }

    [Fact]
    public void DailyCalculator_OneHour_CeilsToOneDay()
    {
        var calc = new DailyTariffCalculator();
        var start = DateTime.UtcNow;
        var cost = calc.Calculate(_tariff, start, start.AddHours(1));
        cost.Should().Be(100m);
    }

    [Fact]
    public void MonthlyCalculator_OneDay_CeilsToOneMonth()
    {
        var calc = new MonthlyTariffCalculator();
        var start = DateTime.UtcNow;
        var cost = calc.Calculate(_tariff, start, start.AddDays(1));
        cost.Should().Be(2000m);
    }

    [Fact]
    public void MonthlyCalculator_ThreeMonths_ReturnsThreeTimesRate()
    {
        var calc = new MonthlyTariffCalculator();
        var start = DateTime.UtcNow;
        var cost = calc.Calculate(_tariff, start, start.AddDays(90));
        cost.Should().Be(6000m);
    }

    [Fact]
    public void HourlyCalculator_ExactlyOneHour_DoesNotCeil()
    {
        var calc = new HourlyTariffCalculator();
        var start = DateTime.UtcNow;
        var cost = calc.Calculate(_tariff, start, start.AddHours(1));
        cost.Should().Be(20m);
    }

    [Fact]
    public void DailyCalculator_ExactlyOneDay_DoesNotCeil()
    {
        var calc = new DailyTariffCalculator();
        var start = DateTime.UtcNow;
        var cost = calc.Calculate(_tariff, start, start.AddDays(1));
        cost.Should().Be(100m);
    }
}
