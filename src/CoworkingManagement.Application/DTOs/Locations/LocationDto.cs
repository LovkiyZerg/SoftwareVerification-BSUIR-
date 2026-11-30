namespace CoworkingManagement.Application.DTOs.Locations;

public record LocationDto(Guid Id, string Name, string Address, string Description, int TotalZones);
