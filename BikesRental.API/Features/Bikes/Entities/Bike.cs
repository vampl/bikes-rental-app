namespace BikesRental.API.Features.Bikes.Entities;

public class Bike
{
    public Guid Id { get; set; }

    public string Model { get; set; } = string.Empty;

    public bool IsAvailable { get; set; }

    public DateTimeOffset? LastMaintenanceDate { get; set; }

    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
}

