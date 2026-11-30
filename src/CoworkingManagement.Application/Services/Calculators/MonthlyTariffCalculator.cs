using CoworkingManagement.Domain.Entities;
using CoworkingManagement.Domain.Enums;

namespace CoworkingManagement.Application.Services.Calculators;

public class MonthlyTariffCalculator : ITariffCalculator
{
    public TariffType TariffType => TariffType.Monthly;

    public decimal Calculate(Tariff tariff, DateTime startTime, DateTime endTime)
    {
        var days = (decimal)(endTime - startTime).TotalDays;
        var months = Math.Ceiling(days / 30m);
        return months * tariff.MonthlyRate;
    }

    public string GetDescription(DateTime startTime, DateTime endTime)
    {
        var months = Math.Ceiling((endTime - startTime).TotalDays / 30.0);
        return $"{months} month(s)";
    }
}
