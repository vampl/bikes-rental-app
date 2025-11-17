namespace BikesRental.API.Features.Bikes.Models;

public class BikeDto
{
    public Guid Id { get; set; } = Guid.CreateVersion7();

    public string Model { get; set; } = string.Empty;
    
    public bool IsAvailable { get; set; }
    
    public DateTimeOffset LastMaintenanceDate { get; set; }
}
