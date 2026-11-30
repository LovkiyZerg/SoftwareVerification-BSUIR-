namespace CoworkingManagement.Application.DTOs.Zones;

public record UpdateZoneRequest(string Name, int Capacity, bool IsAvailable);
