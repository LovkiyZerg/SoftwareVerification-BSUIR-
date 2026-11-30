using CoworkingManagement.Domain.Enums;

namespace CoworkingManagement.Application.DTOs.Zones;

public record ZoneFilterRequest(Guid? LocationId = null, ZoneType? Type = null, bool? IsAvailable = null);
