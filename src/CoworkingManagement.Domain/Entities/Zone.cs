using CoworkingManagement.Domain.Enums;

namespace CoworkingManagement.Domain.Entities;

public class Zone
{
    public Guid Id { get; set; }
    public Guid LocationId { get; set; }
    public Location Location { get; set; } = null!;
    public string Name { get; set; } = string.Empty;
    public ZoneType Type { get; set; }
    public int Capacity { get; set; }
    public bool IsAvailable { get; set; } = true;
    public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
}
