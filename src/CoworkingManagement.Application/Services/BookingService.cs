using CoworkingManagement.Application.Common;
using CoworkingManagement.Application.DTOs.Bookings;
using CoworkingManagement.Application.Services.Calculators;
using CoworkingManagement.Application.Services.Interfaces;
using CoworkingManagement.Domain.Entities;
using CoworkingManagement.Domain.Enums;
using CoworkingManagement.Domain.Interfaces;

namespace CoworkingManagement.Application.Services;

public class BookingService : IBookingService
{
    private readonly IBookingRepository _bookingRepository;
    private readonly IZoneRepository _zoneRepository;
    private readonly ITariffRepository _tariffRepository;
    private readonly IEnumerable<ITariffCalculator> _calculators;

    public BookingService(
        IBookingRepository bookingRepository,
        IZoneRepository zoneRepository,
        ITariffRepository tariffRepository,
        IEnumerable<ITariffCalculator> calculators)
    {
        _bookingRepository = bookingRepository;
        _zoneRepository = zoneRepository;
        _tariffRepository = tariffRepository;
        _calculators = calculators;
    }

    public async Task<Result<IEnumerable<BookingDto>>> GetUserBookingsAsync(Guid userId)
    {
        var bookings = await _bookingRepository.GetByUserIdAsync(userId);
        return Result.Success(bookings.Select(MapToDto));
    }

    public async Task<Result<IEnumerable<BookingDto>>> GetAllBookingsAsync()
    {
        var bookings = await _bookingRepository.GetAllAsync();
        return Result.Success(bookings.Select(MapToDto));
    }

    public async Task<Result<BookingDto>> GetByIdAsync(Guid id)
    {
        var booking = await _bookingRepository.GetByIdAsync(id);
        if (booking == null)
            return Result.Failure<BookingDto>(AppErrors.Booking.NotFound);

        return Result.Success(MapToDto(booking));
    }

    public async Task<Result<BookingDto>> CreateAsync(Guid userId, CreateBookingRequest request)
    {
        if (request.StartTime >= request.EndTime)
            return Result.Failure<BookingDto>(AppErrors.Booking.InvalidTimeRange);

        if (request.StartTime < DateTime.UtcNow)
            return Result.Failure<BookingDto>(AppErrors.Booking.PastStartTime);

        var zone = await _zoneRepository.GetByIdAsync(request.ZoneId);
        if (zone == null)
            return Result.Failure<BookingDto>(AppErrors.Zone.NotFound);

        if (!zone.IsAvailable)
            return Result.Failure<BookingDto>(AppErrors.Zone.NotAvailable);

        if (await HasOverlapAsync(request.ZoneId, request.StartTime, request.EndTime))
            return Result.Failure<BookingDto>(AppErrors.Booking.TimeOverlap);

        var tariff = await _tariffRepository.GetByZoneTypeAsync(zone.Type);
        if (tariff == null)
            return Result.Failure<BookingDto>(AppErrors.Tariff.NotFound);

        var calculator = _calculators.FirstOrDefault(c => c.TariffType == request.TariffType);
        if (calculator == null)
            return Result.Failure<BookingDto>(AppErrors.Tariff.UnsupportedType);

        var totalCost = calculator.Calculate(tariff, request.StartTime, request.EndTime);

        var booking = new Booking
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            ZoneId = request.ZoneId,
            StartTime = request.StartTime,
            EndTime = request.EndTime,
            TariffType = request.TariffType,
            TotalCost = totalCost,
            Status = BookingStatus.Active,
            CreatedAt = DateTime.UtcNow
        };

        await _bookingRepository.AddAsync(booking);
        booking.Zone = zone;

        return Result.Success(MapToDto(booking));
    }

    public async Task<Result> CancelAsync(Guid id, Guid userId, bool isAdmin)
    {
        var booking = await _bookingRepository.GetByIdAsync(id);
        if (booking == null)
            return Result.Failure(AppErrors.Booking.NotFound);

        if (!isAdmin && booking.UserId != userId)
            return Result.Failure(AppErrors.Booking.AccessDenied);

        booking.Status = BookingStatus.Cancelled;
        await _bookingRepository.UpdateAsync(booking);

        return Result.Success();
    }

    private async Task<bool> HasOverlapAsync(Guid zoneId, DateTime start, DateTime end)
    {
        var bookings = await _bookingRepository.GetByZoneIdAsync(zoneId);
        return bookings.Any(b =>
            b.Status == BookingStatus.Active &&
            b.StartTime < end &&
            b.EndTime > start);
    }

    private static BookingDto MapToDto(Booking b) =>
        new(b.Id, b.UserId, b.User?.Name ?? string.Empty, b.ZoneId,
            b.Zone?.Name ?? string.Empty, b.StartTime, b.EndTime,
            b.TariffType, b.TotalCost, b.Status, b.CreatedAt);
}
