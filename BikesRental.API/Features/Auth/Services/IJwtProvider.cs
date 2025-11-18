namespace BikesRental.API.Features.Auth.Services;

public interface IJwtProvider
{
    string Generate(Guid userId, string login);
}
