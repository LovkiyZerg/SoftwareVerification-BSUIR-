using CoworkingManagement.Domain.Enums;

namespace CoworkingManagement.Application.DTOs.Tariffs;

public record CreateTariffRequest(ZoneType ZoneType, decimal HourlyRate, decimal DailyRate, decimal MonthlyRate);
