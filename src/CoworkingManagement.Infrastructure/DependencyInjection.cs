using CoworkingManagement.Application.Interfaces;
using CoworkingManagement.Domain.Interfaces;
using CoworkingManagement.Infrastructure.Data;
using CoworkingManagement.Infrastructure.Repositories;
using CoworkingManagement.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace CoworkingManagement.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddDbContext<AppDbContext>(options =>
            options.UseSqlite(configuration.GetConnectionString("DefaultConnection")));

        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IZoneRepository, ZoneRepository>();
        services.AddScoped<IBookingRepository, BookingRepository>();
        services.AddScoped<ITariffRepository, TariffRepository>();
        services.AddScoped<ILocationRepository, LocationRepository>();

        services.AddScoped<IJwtTokenService, JwtTokenService>();
        services.AddScoped<IPasswordHasher, PasswordHasher>();

        return services;
    }
}
