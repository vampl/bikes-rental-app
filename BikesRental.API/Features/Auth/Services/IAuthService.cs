using BikesRental.API.Common;

namespace BikesRental.API.Features.Auth.Services;

public interface IAuthService
{
    Result<string> Login(string login, string password);
    
    Result<string> Register(string login, string password);
}