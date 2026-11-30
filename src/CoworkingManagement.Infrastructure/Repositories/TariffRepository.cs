using CoworkingManagement.Domain.Entities;
using CoworkingManagement.Domain.Enums;
using CoworkingManagement.Domain.Interfaces;
using CoworkingManagement.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CoworkingManagement.Infrastructure.Repositories;

public class TariffRepository : ITariffRepository
{
    private readonly AppDbContext _context;

    public TariffRepository(AppDbContext context) => _context = context;

    public async Task<Tariff?> GetByIdAsync(Guid id) =>
        await _context.Tariffs.FindAsync(id);

    public async Task<Tariff?> GetByZoneTypeAsync(ZoneType zoneType) =>
        await _context.Tariffs.FirstOrDefaultAsync(t => t.ZoneType == zoneType);

    public async Task<IEnumerable<Tariff>> GetAllAsync() =>
        await _context.Tariffs.ToListAsync();

    public async Task AddAsync(Tariff tariff)
    {
        await _context.Tariffs.AddAsync(tariff);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Tariff tariff)
    {
        _context.Tariffs.Update(tariff);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Guid id)
    {
        var tariff = await _context.Tariffs.FindAsync(id);
        if (tariff is not null)
        {
            _context.Tariffs.Remove(tariff);
            await _context.SaveChangesAsync();
        }
    }
}
