using CoworkingManagement.Domain.Entities;
using CoworkingManagement.Domain.Interfaces;
using CoworkingManagement.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CoworkingManagement.Infrastructure.Repositories;

public class BookingRepository : IBookingRepository
{
    private readonly AppDbContext _context;

    public BookingRepository(AppDbContext context) => _context = context;

    public async Task<Booking?> GetByIdAsync(Guid id) =>
        await _context.Bookings
            .Include(b => b.User)
            .Include(b => b.Zone)
            .FirstOrDefaultAsync(b => b.Id == id);

    public async Task<IEnumerable<Booking>> GetAllAsync() =>
        await _context.Bookings
            .Include(b => b.User)
            .Include(b => b.Zone)
            .OrderByDescending(b => b.CreatedAt)
            .ToListAsync();

    public async Task<IEnumerable<Booking>> GetByUserIdAsync(Guid userId) =>
        await _context.Bookings
            .Include(b => b.User)
            .Include(b => b.Zone)
            .Where(b => b.UserId == userId)
            .OrderByDescending(b => b.CreatedAt)
            .ToListAsync();

    public async Task<IEnumerable<Booking>> GetByZoneIdAsync(Guid zoneId) =>
        await _context.Bookings
            .Where(b => b.ZoneId == zoneId)
            .ToListAsync();

    public async Task AddAsync(Booking booking)
    {
        await _context.Bookings.AddAsync(booking);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Booking booking)
    {
        _context.Bookings.Update(booking);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Guid id)
    {
        var booking = await _context.Bookings.FindAsync(id);
        if (booking is not null)
        {
            _context.Bookings.Remove(booking);
            await _context.SaveChangesAsync();
        }
    }
}
