namespace CoworkingManagement.Domain.Entities;

public class Location
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public ICollection<Zone> Zones { get; set; } = new List<Zone>();
}
