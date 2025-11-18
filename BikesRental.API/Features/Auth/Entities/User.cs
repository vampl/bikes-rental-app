namespace BikesRental.API.Features.Auth.Entities;

public class User
{
    public Guid Id { get; set; }

    public string Login { get; set; } = string.Empty;
    
    public string PasswordHash { get; set; } = string.Empty;

    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
}

