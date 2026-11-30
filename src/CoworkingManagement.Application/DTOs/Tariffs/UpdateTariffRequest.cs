namespace CoworkingManagement.Application.DTOs.Tariffs;

public record UpdateTariffRequest(decimal HourlyRate, decimal DailyRate, decimal MonthlyRate);
