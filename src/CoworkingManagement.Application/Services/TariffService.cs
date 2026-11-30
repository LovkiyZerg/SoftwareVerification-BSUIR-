using CoworkingManagement.Application.Common;
using CoworkingManagement.Application.DTOs.Tariffs;
using CoworkingManagement.Application.Services.Calculators;
using CoworkingManagement.Application.Services.Interfaces;
using CoworkingManagement.Domain.Entities;
using CoworkingManagement.Domain.Interfaces;

namespace CoworkingManagement.Application.Services;

public class TariffService : ITariffService
{
    private readonly ITariffRepository _tariffRepository;
    private readonly IEnumerable<ITariffCalculator> _calculators;

    public TariffService(ITariffRepository tariffRepository, IEnumerable<ITariffCalculator> calculators)
    {
        _tariffRepository = tariffRepository;
        _calculators = calculators;
    }

    public async Task<Result<IEnumerable<TariffDto>>> GetAllAsync()
    {
        var tariffs = await _tariffRepository.GetAllAsync();
        return Result.Success(tariffs.Select(MapToDto));
    }

    public async Task<Result<TariffDto>> GetByIdAsync(Guid id)
    {
        var tariff = await _tariffRepository.GetByIdAsync(id);
        if (tariff == null)
            return Result.Failure<TariffDto>(AppErrors.Tariff.NotFound);

        return Result.Success(MapToDto(tariff));
    }

    public async Task<Result<TariffDto>> CreateAsync(CreateTariffRequest request)
    {
        var existing = await _tariffRepository.GetByZoneTypeAsync(request.ZoneType);
        if (existing != null)
            return Result.Failure<TariffDto>(AppErrors.Tariff.AlreadyExists);

        var tariff = new Tariff
        {
            Id = Guid.NewGuid(),
            ZoneType = request.ZoneType,
            HourlyRate = request.HourlyRate,
            DailyRate = request.DailyRate,
            MonthlyRate = request.MonthlyRate
        };

        await _tariffRepository.AddAsync(tariff);
        return Result.Success(MapToDto(tariff));
    }

    public async Task<Result<TariffDto>> UpdateAsync(Guid id, UpdateTariffRequest request)
    {
        var tariff = await _tariffRepository.GetByIdAsync(id);
        if (tariff == null)
            return Result.Failure<TariffDto>(AppErrors.Tariff.NotFound);

        tariff.HourlyRate = request.HourlyRate;
        tariff.DailyRate = request.DailyRate;
        tariff.MonthlyRate = request.MonthlyRate;

        await _tariffRepository.UpdateAsync(tariff);
        return Result.Success(MapToDto(tariff));
    }

    public async Task<Result> DeleteAsync(Guid id)
    {
        var tariff = await _tariffRepository.GetByIdAsync(id);
        if (tariff == null)
            return Result.Failure(AppErrors.Tariff.NotFound);

        await _tariffRepository.DeleteAsync(id);
        return Result.Success();
    }

    public async Task<Result<CalculateCostResponse>> CalculateCostAsync(CalculateCostRequest request)
    {
        if (request.StartTime >= request.EndTime)
            return Result.Failure<CalculateCostResponse>(AppErrors.Booking.InvalidTimeRange);

        var tariff = await _tariffRepository.GetByZoneTypeAsync(request.ZoneType);
        if (tariff == null)
            return Result.Failure<CalculateCostResponse>(AppErrors.Tariff.NotFound);

        var calculator = _calculators.FirstOrDefault(c => c.TariffType == request.TariffType);
        if (calculator == null)
            return Result.Failure<CalculateCostResponse>(AppErrors.Tariff.UnsupportedType);

        var cost = calculator.Calculate(tariff, request.StartTime, request.EndTime);
        var description = calculator.GetDescription(request.StartTime, request.EndTime);

        return Result.Success(new CalculateCostResponse(cost, $"Cost for {description}: {cost:C}"));
    }

    private static TariffDto MapToDto(Tariff t) =>
        new(t.Id, t.ZoneType, t.HourlyRate, t.DailyRate, t.MonthlyRate);
}
