using CoworkingManagement.Application.Common;
using CoworkingManagement.Application.DTOs.Zones;

namespace CoworkingManagement.Application.Services.Interfaces;

public interface IZoneService
{
    Task<Result<IEnumerable<ZoneDto>>> GetAllAsync(ZoneFilterRequest filter);
    Task<Result<ZoneDto>> GetByIdAsync(Guid id);
    Task<Result<ZoneDto>> CreateAsync(CreateZoneRequest request);
    Task<Result<ZoneDto>> UpdateAsync(Guid id, UpdateZoneRequest request);
    Task<Result> DeleteAsync(Guid id);
}
