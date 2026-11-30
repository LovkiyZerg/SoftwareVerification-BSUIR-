using CoworkingManagement.Application.Services;
using CoworkingManagement.Application.Services.Calculators;
using CoworkingManagement.Application.Services.Interfaces;
using Microsoft.Extensions.DependencyInjection;

namespace CoworkingManagement.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IZoneService, ZoneService>();
        services.AddScoped<IBookingService, BookingService>();
        services.AddScoped<ITariffService, TariffService>();
        services.AddScoped<ILocationService, LocationService>();

        services.AddScoped<ITariffCalculator, HourlyTariffCalculator>();
        services.AddScoped<ITariffCalculator, DailyTariffCalculator>();
        services.AddScoped<ITariffCalculator, MonthlyTariffCalculator>();

        return services;
    }
}
