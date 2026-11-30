using CoworkingManagement.Application.Common;
using CoworkingManagement.Application.DTOs.Locations;
using CoworkingManagement.Application.Services.Interfaces;
using CoworkingManagement.Domain.Entities;
using CoworkingManagement.Domain.Enums;
using CoworkingManagement.Domain.Interfaces;

namespace CoworkingManagement.Application.Services;

public class LocationService : ILocationService
{
    private readonly ILocationRepository _locationRepository;
    private readonly IZoneRepository _zoneRepository;
    private readonly IBookingRepository _bookingRepository;

    public LocationService(
        ILocationRepository locationRepository,
        IZoneRepository zoneRepository,
        IBookingRepository bookingRepository)
    {
        _locationRepository = locationRepository;
        _zoneRepository = zoneRepository;
        _bookingRepository = bookingRepository;
    }

    public async Task<Result<IEnumerable<LocationDto>>> GetAllAsync()
    {
        var locations = await _locationRepository.GetAllAsync();
        return Result.Success(locations.Select(l =>
            new LocationDto(l.Id, l.Name, l.Address, l.Description, l.Zones.Count)));
    }

    public async Task<Result<LocationDto>> GetByIdAsync(Guid id)
    {
        var location = await _locationRepository.GetByIdAsync(id);
        if (location == null)
            return Result.Failure<LocationDto>(AppErrors.Location.NotFound);

        return Result.Success(new LocationDto(location.Id, location.Name, location.Address, location.Description, location.Zones.Count));
    }

    public async Task<Result<LocationLoadDto>> GetLoadAsync(Guid id)
    {
        var location = await _locationRepository.GetByIdAsync(id);
        if (location == null)
            return Result.Failure<LocationLoadDto>(AppErrors.Location.NotFound);

        var zones = (await _zoneRepository.GetByLocationIdAsync(id)).ToList();
        var now = DateTime.UtcNow;
        var occupiedCount = 0;
        var zoneInfos = new List<ZoneLoadInfo>();

        foreach (var zone in zones)
        {
            var bookings = await _bookingRepository.GetByZoneIdAsync(zone.Id);
            var activeNow = bookings.Count(b =>
                b.Status == BookingStatus.Active &&
                b.StartTime <= now &&
                b.EndTime >= now);

            if (activeNow > 0) occupiedCount++;

            zoneInfos.Add(new ZoneLoadInfo(
                zone.Id, zone.Name, zone.Type.ToString(),
                zone.Capacity, activeNow, activeNow > 0));
        }

        return Result.Success(new LocationLoadDto(id, location.Name, zones.Count, occupiedCount, zoneInfos));
    }

    public async Task<Result<LocationDto>> CreateAsync(CreateLocationRequest request)
    {
        var location = new Location
        {
            Id = Guid.NewGuid(),
            Name = request.Name,
            Address = request.Address,
            Description = request.Description
        };

        await _locationRepository.AddAsync(location);
        return Result.Success(new LocationDto(location.Id, location.Name, location.Address, location.Description, 0));
    }

    public async Task<Result> DeleteAsync(Guid id)
    {
        var location = await _locationRepository.GetByIdAsync(id);
        if (location == null)
            return Result.Failure(AppErrors.Location.NotFound);

        await _locationRepository.DeleteAsync(id);
        return Result.Success();
    }
}
