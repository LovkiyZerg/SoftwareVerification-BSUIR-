using CoworkingManagement.Domain.Enums;

namespace CoworkingManagement.Domain.Entities;

public class Tariff
{
    public Guid Id { get; set; }
    public ZoneType ZoneType { get; set; }
    public decimal HourlyRate { get; set; }
    public decimal DailyRate { get; set; }
    public decimal MonthlyRate { get; set; }
}
