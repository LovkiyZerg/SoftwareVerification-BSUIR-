using CoworkingManagement.Domain.Enums;

namespace CoworkingManagement.Application.DTOs.Zones;

public record CreateZoneRequest(Guid LocationId, string Name, ZoneType Type, int Capacity);
