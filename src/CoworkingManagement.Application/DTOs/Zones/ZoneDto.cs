using CoworkingManagement.Domain.Enums;

namespace CoworkingManagement.Application.DTOs.Zones;

public record ZoneDto(
    Guid Id,
    Guid LocationId,
    string LocationName,
    string Name,
    ZoneType Type,
    int Capacity,
    bool IsAvailable);
