using CoworkingManagement.Application.Common;
using CoworkingManagement.Application.DTOs.Zones;
using CoworkingManagement.Application.Services.Interfaces;
using CoworkingManagement.Domain.Entities;
using CoworkingManagement.Domain.Interfaces;

namespace CoworkingManagement.Application.Services;

public class ZoneService : IZoneService
{
    private readonly IZoneRepository _zoneRepository;
    private readonly ILocationRepository _locationRepository;

    public ZoneService(IZoneRepository zoneRepository, ILocationRepository locationRepository)
    {
        _zoneRepository = zoneRepository;
        _locationRepository = locationRepository;
    }

    public async Task<Result<IEnumerable<ZoneDto>>> GetAllAsync(ZoneFilterRequest filter)
    {
        var zones = await _zoneRepository.GetAllAsync();

        if (filter.LocationId.HasValue)
            zones = zones.Where(z => z.LocationId == filter.LocationId.Value);

        if (filter.Type.HasValue)
            zones = zones.Where(z => z.Type == filter.Type.Value);

        if (filter.IsAvailable.HasValue)
            zones = zones.Where(z => z.IsAvailable == filter.IsAvailable.Value);

        return Result.Success(zones.Select(MapToDto));
    }

    public async Task<Result<ZoneDto>> GetByIdAsync(Guid id)
    {
        var zone = await _zoneRepository.GetByIdAsync(id);
        if (zone == null)
            return Result.Failure<ZoneDto>(AppErrors.Zone.NotFound);

        return Result.Success(MapToDto(zone));
    }

    public async Task<Result<ZoneDto>> CreateAsync(CreateZoneRequest request)
    {
        var location = await _locationRepository.GetByIdAsync(request.LocationId);
        if (location == null)
            return Result.Failure<ZoneDto>(AppErrors.Zone.LocationNotFound);

        var zone = new Zone
        {
            Id = Guid.NewGuid(),
            LocationId = request.LocationId,
            Name = request.Name,
            Type = request.Type,
            Capacity = request.Capacity,
            IsAvailable = true
        };

        await _zoneRepository.AddAsync(zone);
        zone.Location = location;

        return Result.Success(MapToDto(zone));
    }

    public async Task<Result<ZoneDto>> UpdateAsync(Guid id, UpdateZoneRequest request)
    {
        var zone = await _zoneRepository.GetByIdAsync(id);
        if (zone == null)
            return Result.Failure<ZoneDto>(AppErrors.Zone.NotFound);

        zone.Name = request.Name;
        zone.Capacity = request.Capacity;
        zone.IsAvailable = request.IsAvailable;

        await _zoneRepository.UpdateAsync(zone);

        return Result.Success(MapToDto(zone));
    }

    public async Task<Result> DeleteAsync(Guid id)
    {
        var zone = await _zoneRepository.GetByIdAsync(id);
        if (zone == null)
            return Result.Failure(AppErrors.Zone.NotFound);

        await _zoneRepository.DeleteAsync(id);
        return Result.Success();
    }

    private static ZoneDto MapToDto(Zone z) =>
        new(z.Id, z.LocationId, z.Location?.Name ?? string.Empty, z.Name, z.Type, z.Capacity, z.IsAvailable);
}
