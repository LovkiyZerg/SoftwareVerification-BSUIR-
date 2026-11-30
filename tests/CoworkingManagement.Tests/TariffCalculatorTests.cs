using CoworkingManagement.Application.Services.Calculators;
using CoworkingManagement.Domain.Entities;
using CoworkingManagement.Domain.Enums;
using FluentAssertions;
using Xunit;

namespace CoworkingManagement.Tests;

public class TariffCalculatorTests
{
    private readonly Tariff _tariff = new()
    {
        Id = Guid.NewGuid(),
        ZoneType = ZoneType.Workspace,
        HourlyRate = 10m,
        DailyRate = 60m,
        MonthlyRate = 1200m
    };

    [Fact]
    public void HourlyCalculator_ExactHours_ReturnsCorrectCost()
    {
        var calc = new HourlyTariffCalculator();
        var start = DateTime.UtcNow;

        var cost = calc.Calculate(_tariff, start, start.AddHours(3));

        cost.Should().Be(30m);
    }

    [Fact]
    public void HourlyCalculator_PartialHour_CeilsToNextHour()
    {
        var calc = new HourlyTariffCalculator();
        var start = DateTime.UtcNow;

        var cost = calc.Calculate(_tariff, start, start.AddMinutes(90));

        cost.Should().Be(20m);
    }

    [Fact]
    public void HourlyCalculator_TwoAndHalfHours_CeilsToThree()
    {
        var calc = new HourlyTariffCalculator();
        var start = DateTime.UtcNow;

        var cost = calc.Calculate(_tariff, start, start.AddHours(2.5));

        cost.Should().Be(30m);
    }

    [Fact]
    public void DailyCalculator_ExactDays_ReturnsCorrectCost()
    {
        var calc = new DailyTariffCalculator();
        var start = DateTime.UtcNow;

        var cost = calc.Calculate(_tariff, start, start.AddDays(2));

        cost.Should().Be(120m);
    }

    [Fact]
    public void DailyCalculator_PartialDay_CeilsToNextDay()
    {
        var calc = new DailyTariffCalculator();
        var start = DateTime.UtcNow;

        var cost = calc.Calculate(_tariff, start, start.AddDays(2.5));

        cost.Should().Be(180m);
    }

    [Fact]
    public void MonthlyCalculator_ExactMonths_ReturnsCorrectCost()
    {
        var calc = new MonthlyTariffCalculator();
        var start = DateTime.UtcNow;

        var cost = calc.Calculate(_tariff, start, start.AddDays(30));

        cost.Should().Be(1200m);
    }

    [Fact]
    public void MonthlyCalculator_PartialMonth_CeilsToNextMonth()
    {
        var calc = new MonthlyTariffCalculator();
        var start = DateTime.UtcNow;

        var cost = calc.Calculate(_tariff, start, start.AddDays(45));

        cost.Should().Be(2400m);
    }

    [Fact]
    public void HourlyCalculator_TariffType_IsHourly()
    {
        var calc = new HourlyTariffCalculator();
        calc.TariffType.Should().Be(TariffType.Hourly);
    }

    [Fact]
    public void DailyCalculator_TariffType_IsDaily()
    {
        var calc = new DailyTariffCalculator();
        calc.TariffType.Should().Be(TariffType.Daily);
    }

    [Fact]
    public void MonthlyCalculator_TariffType_IsMonthly()
    {
        var calc = new MonthlyTariffCalculator();
        calc.TariffType.Should().Be(TariffType.Monthly);
    }

    [Theory]
    [InlineData(1, 10)]
    [InlineData(2, 20)]
    [InlineData(5, 50)]
    [InlineData(8, 80)]
    public void HourlyCalculator_VariousHours_ReturnsExpectedCost(int hours, decimal expected)
    {
        var calc = new HourlyTariffCalculator();
        var start = DateTime.UtcNow;

        var cost = calc.Calculate(_tariff, start, start.AddHours(hours));

        cost.Should().Be(expected);
    }
}
