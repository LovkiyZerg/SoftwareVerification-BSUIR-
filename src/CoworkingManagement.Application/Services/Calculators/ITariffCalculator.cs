using CoworkingManagement.Domain.Entities;
using CoworkingManagement.Domain.Enums;

namespace CoworkingManagement.Application.Services.Calculators;

public interface ITariffCalculator
{
    TariffType TariffType { get; }
    decimal Calculate(Tariff tariff, DateTime startTime, DateTime endTime);
    string GetDescription(DateTime startTime, DateTime endTime);
}
