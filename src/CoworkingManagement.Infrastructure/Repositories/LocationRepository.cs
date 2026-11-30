using CoworkingManagement.Domain.Entities;
using CoworkingManagement.Domain.Interfaces;
using CoworkingManagement.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CoworkingManagement.Infrastructure.Repositories;

public class LocationRepository : ILocationRepository
{
    private readonly AppDbContext _context;

    public LocationRepository(AppDbContext context) => _context = context;

    public async Task<Location?> GetByIdAsync(Guid id) =>
        await _context.Locations.Include(l => l.Zones).FirstOrDefaultAsync(l => l.Id == id);

    public async Task<IEnumerable<Location>> GetAllAsync() =>
        await _context.Locations.Include(l => l.Zones).ToListAsync();

    public async Task AddAsync(Location location)
    {
        await _context.Locations.AddAsync(location);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Location location)
    {
        _context.Locations.Update(location);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Guid id)
    {
        var location = await _context.Locations.FindAsync(id);
        if (location is not null)
        {
            _context.Locations.Remove(location);
            await _context.SaveChangesAsync();
        }
    }
}
