using CoworkingManagement.Domain.Entities;
using CoworkingManagement.Domain.Enums;

namespace CoworkingManagement.Application.Services.Calculators;

public class DailyTariffCalculator : ITariffCalculator
{
    public TariffType TariffType => TariffType.Daily;

    public decimal Calculate(Tariff tariff, DateTime startTime, DateTime endTime)
    {
        var days = (decimal)(endTime - startTime).TotalDays;
        return Math.Ceiling(days) * tariff.DailyRate;
    }

    public string GetDescription(DateTime startTime, DateTime endTime)
    {
        var days = Math.Ceiling((endTime - startTime).TotalDays);
        return $"{days} day(s)";
    }
}
