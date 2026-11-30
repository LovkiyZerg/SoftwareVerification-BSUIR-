using CoworkingManagement.Domain.Enums;

namespace CoworkingManagement.Application.DTOs.Bookings;

public record CreateBookingRequest(
    Guid ZoneId,
    DateTime StartTime,
    DateTime EndTime,
    TariffType TariffType);
