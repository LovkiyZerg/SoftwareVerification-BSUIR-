using CoworkingManagement.Domain.Entities;
using CoworkingManagement.Domain.Enums;

namespace CoworkingManagement.Domain.Interfaces;

public interface ITariffRepository
{
    Task<Tariff?> GetByIdAsync(Guid id);
    Task<Tariff?> GetByZoneTypeAsync(ZoneType zoneType);
    Task<IEnumerable<Tariff>> GetAllAsync();
    Task AddAsync(Tariff tariff);
    Task UpdateAsync(Tariff tariff);
    Task DeleteAsync(Guid id);
}
