using CoworkingManagement.Domain.Entities;
using CoworkingManagement.Domain.Enums;

namespace CoworkingManagement.Domain.Interfaces;

public interface IZoneRepository
{
    Task<Zone?> GetByIdAsync(Guid id);
    Task<IEnumerable<Zone>> GetAllAsync();
    Task<IEnumerable<Zone>> GetByLocationIdAsync(Guid locationId);
    Task<IEnumerable<Zone>> GetAvailableAsync();
    Task AddAsync(Zone zone);
    Task UpdateAsync(Zone zone);
    Task DeleteAsync(Guid id);
}
