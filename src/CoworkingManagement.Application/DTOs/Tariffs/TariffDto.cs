using CoworkingManagement.Domain.Enums;

namespace CoworkingManagement.Application.DTOs.Tariffs;

public record TariffDto(Guid Id, ZoneType ZoneType, decimal HourlyRate, decimal DailyRate, decimal MonthlyRate);
