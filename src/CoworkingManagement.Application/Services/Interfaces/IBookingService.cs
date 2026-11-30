using CoworkingManagement.Application.Common;
using CoworkingManagement.Application.DTOs.Bookings;

namespace CoworkingManagement.Application.Services.Interfaces;

public interface IBookingService
{
    Task<Result<IEnumerable<BookingDto>>> GetUserBookingsAsync(Guid userId);
    Task<Result<IEnumerable<BookingDto>>> GetAllBookingsAsync();
    Task<Result<BookingDto>> GetByIdAsync(Guid id);
    Task<Result<BookingDto>> CreateAsync(Guid userId, CreateBookingRequest request);
    Task<Result> CancelAsync(Guid id, Guid userId, bool isAdmin);
}
