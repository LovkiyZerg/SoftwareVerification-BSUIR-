using CoworkingManagement.Domain.Entities;
using CoworkingManagement.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace CoworkingManagement.Infrastructure.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<User> Users => Set<User>();
    public DbSet<Location> Locations => Set<Location>();
    public DbSet<Zone> Zones => Set<Zone>();
    public DbSet<Booking> Bookings => Set<Booking>();
    public DbSet<Tariff> Tariffs => Set<Tariff>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<User>(b =>
        {
            b.HasKey(u => u.Id);
            b.HasIndex(u => u.Email).IsUnique();
            b.Property(u => u.Name).IsRequired().HasMaxLength(100);
            b.Property(u => u.Email).IsRequired().HasMaxLength(200);
            b.Property(u => u.PasswordHash).IsRequired();
            b.Property(u => u.Role).HasConversion<string>();
        });

        modelBuilder.Entity<Location>(b =>
        {
            b.HasKey(l => l.Id);
            b.Property(l => l.Name).IsRequired().HasMaxLength(200);
            b.Property(l => l.Address).IsRequired().HasMaxLength(500);
            b.HasMany(l => l.Zones)
             .WithOne(z => z.Location)
             .HasForeignKey(z => z.LocationId)
             .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Zone>(b =>
        {
            b.HasKey(z => z.Id);
            b.Property(z => z.Name).IsRequired().HasMaxLength(200);
            b.Property(z => z.Type).HasConversion<string>();
        });

        modelBuilder.Entity<Booking>(b =>
        {
            b.HasKey(bk => bk.Id);
            b.Property(bk => bk.TotalCost).HasPrecision(18, 2);
            b.Property(bk => bk.TariffType).HasConversion<string>();
            b.Property(bk => bk.Status).HasConversion<string>();
            b.HasOne(bk => bk.User)
             .WithMany(u => u.Bookings)
             .HasForeignKey(bk => bk.UserId)
             .OnDelete(DeleteBehavior.Restrict);
            b.HasOne(bk => bk.Zone)
             .WithMany(z => z.Bookings)
             .HasForeignKey(bk => bk.ZoneId)
             .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Tariff>(b =>
        {
            b.HasKey(t => t.Id);
            b.HasIndex(t => t.ZoneType).IsUnique();
            b.Property(t => t.ZoneType).HasConversion<string>();
            b.Property(t => t.HourlyRate).HasPrecision(18, 2);
            b.Property(t => t.DailyRate).HasPrecision(18, 2);
            b.Property(t => t.MonthlyRate).HasPrecision(18, 2);
        });
    }
}
