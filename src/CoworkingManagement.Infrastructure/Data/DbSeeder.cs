using CoworkingManagement.Application.Interfaces;
using CoworkingManagement.Domain.Entities;
using CoworkingManagement.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace CoworkingManagement.Infrastructure.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(AppDbContext context, IPasswordHasher passwordHasher)
    {
        await context.Database.EnsureCreatedAsync();

        if (!await context.Users.AnyAsync())
        {
            context.Users.Add(new User
            {
                Id = Guid.NewGuid(),
                Name = "Administrator",
                Email = "admin@coworking.com",
                PasswordHash = passwordHasher.Hash("Admin123!"),
                Role = UserRole.Admin
            });
            await context.SaveChangesAsync();
        }

        if (!await context.Tariffs.AnyAsync())
        {
            context.Tariffs.AddRange(
                new Tariff { Id = Guid.NewGuid(), ZoneType = ZoneType.Workspace,   HourlyRate = 5m,  DailyRate = 30m,  MonthlyRate = 500m  },
                new Tariff { Id = Guid.NewGuid(), ZoneType = ZoneType.MeetingRoom, HourlyRate = 15m, DailyRate = 100m, MonthlyRate = 1500m },
                new Tariff { Id = Guid.NewGuid(), ZoneType = ZoneType.Office,      HourlyRate = 25m, DailyRate = 150m, MonthlyRate = 2500m }
            );
            await context.SaveChangesAsync();
        }

        if (!await context.Locations.AnyAsync())
        {
            var locationId = Guid.NewGuid();
            context.Locations.Add(new Location
            {
                Id = locationId,
                Name = "Main Coworking Hub",
                Address = "123 Business Avenue",
                Description = "Our flagship coworking location in the city center"
            });

            context.Zones.AddRange(
                new Zone { Id = Guid.NewGuid(), LocationId = locationId, Name = "Open Workspace A", Type = ZoneType.Workspace,   Capacity = 20, IsAvailable = true },
                new Zone { Id = Guid.NewGuid(), LocationId = locationId, Name = "Open Workspace B", Type = ZoneType.Workspace,   Capacity = 15, IsAvailable = true },
                new Zone { Id = Guid.NewGuid(), LocationId = locationId, Name = "Meeting Room 1",   Type = ZoneType.MeetingRoom, Capacity = 8,  IsAvailable = true },
                new Zone { Id = Guid.NewGuid(), LocationId = locationId, Name = "Meeting Room 2",   Type = ZoneType.MeetingRoom, Capacity = 12, IsAvailable = true },
                new Zone { Id = Guid.NewGuid(), LocationId = locationId, Name = "Private Office 1", Type = ZoneType.Office,      Capacity = 4,  IsAvailable = true }
            );
            await context.SaveChangesAsync();
        }
    }
}
