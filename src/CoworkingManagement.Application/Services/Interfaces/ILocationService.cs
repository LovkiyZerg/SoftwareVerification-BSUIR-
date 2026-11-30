using CoworkingManagement.Application.Common;
using CoworkingManagement.Application.DTOs.Locations;

namespace CoworkingManagement.Application.Services.Interfaces;

public interface ILocationService
{
    Task<Result<IEnumerable<LocationDto>>> GetAllAsync();
    Task<Result<LocationDto>> GetByIdAsync(Guid id);
    Task<Result<LocationLoadDto>> GetLoadAsync(Guid id);
    Task<Result<LocationDto>> CreateAsync(CreateLocationRequest request);
    Task<Result> DeleteAsync(Guid id);
}
