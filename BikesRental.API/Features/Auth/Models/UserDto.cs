namespace BikesRental.API.Features.Auth.Models;

public class UserDto
{
    public Guid Id { get; set; } = Guid.CreateVersion7();

    public string Login { get; set; } = string.Empty;

    public string PasswordHash { get; set; } = string.Empty;
}
