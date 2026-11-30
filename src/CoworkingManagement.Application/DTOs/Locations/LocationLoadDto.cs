namespace CoworkingManagement.Application.DTOs.Locations;

public record ZoneLoadInfo(Guid ZoneId, string ZoneName, string ZoneType, int Capacity, int ActiveBookings, bool IsCurrentlyOccupied);

public record LocationLoadDto(
    Guid LocationId,
    string LocationName,
    int TotalZones,
    int OccupiedZones,
    IEnumerable<ZoneLoadInfo> Zones);
