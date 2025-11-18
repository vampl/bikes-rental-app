namespace BikesRental.API.Features.Auth.Options;

public class JwtOptions
{
    public required string Issuer { get; init; }
    
    public required string Audience { get; init; }

    public required string Key { get; init; }

    public required int ExpireMinutes { get; init; }
}