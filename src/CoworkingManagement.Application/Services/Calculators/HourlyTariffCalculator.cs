using CoworkingManagement.Domain.Entities;
using CoworkingManagement.Domain.Enums;

namespace CoworkingManagement.Application.Services.Calculators;

public class HourlyTariffCalculator : ITariffCalculator
{
    public TariffType TariffType => TariffType.Hourly;

    public decimal Calculate(Tariff tariff, DateTime startTime, DateTime endTime)
    {
        var hours = (decimal)(endTime - startTime).TotalHours;
        return Math.Ceiling(hours) * tariff.HourlyRate;
    }

    public string GetDescription(DateTime startTime, DateTime endTime)
    {
        var hours = Math.Ceiling((endTime - startTime).TotalHours);
        return $"{hours} hour(s) at {0:C}/hr";
    }
}
