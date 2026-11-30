using CoworkingManagement.Domain.Enums;

namespace CoworkingManagement.Application.DTOs.Tariffs;

public record CalculateCostRequest(ZoneType ZoneType, TariffType TariffType, DateTime StartTime, DateTime EndTime);
