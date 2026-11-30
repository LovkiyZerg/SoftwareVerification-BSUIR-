using CoworkingManagement.Domain.Entities;
using CoworkingManagement.Domain.Interfaces;
using CoworkingManagement.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CoworkingManagement.Infrastructure.Repositories;

public class ZoneRepository : IZoneRepository
{
    private readonly AppDbContext _context;

    public ZoneRepository(AppDbContext context) => _context = context;

    public async Task<Zone?> GetByIdAsync(Guid id) =>
        await _context.Zones.Include(z => z.Location).FirstOrDefaultAsync(z => z.Id == id);

    public async Task<IEnumerable<Zone>> GetAllAsync() =>
        await _context.Zones.Include(z => z.Location).ToListAsync();

    public async Task<IEnumerable<Zone>> GetByLocationIdAsync(Guid locationId) =>
        await _context.Zones.Include(z => z.Location)
            .Where(z => z.LocationId == locationId).ToListAsync();

    public async Task<IEnumerable<Zone>> GetAvailableAsync() =>
        await _context.Zones.Include(z => z.Location)
            .Where(z => z.IsAvailable).ToListAsync();

    public async Task AddAsync(Zone zone)
    {
        await _context.Zones.AddAsync(zone);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Zone zone)
    {
        _context.Zones.Update(zone);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Guid id)
    {
        var zone = await _context.Zones.FindAsync(id);
        if (zone is not null)
        {
            _context.Zones.Remove(zone);
            await _context.SaveChangesAsync();
        }
    }
}
