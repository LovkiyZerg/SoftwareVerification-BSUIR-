using CoworkingManagement.Domain.Enums;

namespace CoworkingManagement.Application.DTOs.Bookings;

public record BookingDto(
    Guid Id,
    Guid UserId,
    string UserName,
    Guid ZoneId,
    string ZoneName,
    DateTime StartTime,
    DateTime EndTime,
    TariffType TariffType,
    decimal TotalCost,
    BookingStatus Status,
    DateTime CreatedAt);
