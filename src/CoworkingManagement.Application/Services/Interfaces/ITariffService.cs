using CoworkingManagement.Application.Common;
using CoworkingManagement.Application.DTOs.Tariffs;

namespace CoworkingManagement.Application.Services.Interfaces;

public interface ITariffService
{
    Task<Result<IEnumerable<TariffDto>>> GetAllAsync();
    Task<Result<TariffDto>> GetByIdAsync(Guid id);
    Task<Result<TariffDto>> CreateAsync(CreateTariffRequest request);
    Task<Result<TariffDto>> UpdateAsync(Guid id, UpdateTariffRequest request);
    Task<Result> DeleteAsync(Guid id);
    Task<Result<CalculateCostResponse>> CalculateCostAsync(CalculateCostRequest request);
}
