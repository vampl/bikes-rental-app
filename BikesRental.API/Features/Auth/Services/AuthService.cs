using BikesRental.API.Common;
using BikesRental.API.Features.Auth.Data;
using BikesRental.API.Features.Auth.Entities;
using BikesRental.API.Features.Auth.Models;
using BikesRental.API.Features.Bikes.Exceptions;

namespace BikesRental.API.Features.Auth.Services;

public class AuthService(IUsersRepository repository, IPasswordHasher hasher, IJwtProvider jwtProvider) : IAuthService
{
    public Result<string> Login(string login, string password)
    {
        User? user = repository.GetByLogin(login);

        if (user == null)
        {
            return Result<string>.Fail($"User under @{login} is not found.");
        }

        UserDto userDto = new()
        {
            Id = user.Id, 
            Login = user.Login, 
            PasswordHash = user.PasswordHash
        };

        return hasher.Verify(password, userDto.PasswordHash)
            ? Result<string>.Ok(jwtProvider.Generate(userDto.Id, userDto.Login))
            : Result<string>.Fail("User password is incorrect.");
    }

    public Result<string> Register(string login, string password)
    {
        UserDto userDto = new()
        {
            Login = login, 
            PasswordHash = hasher.Hash(password)
        };

        try
        {
            repository.Add(new User {Id = userDto.Id, Login = userDto.Login, PasswordHash = userDto.PasswordHash});
            
            return Result<string>.Ok(jwtProvider.Generate(userDto.Id, userDto.Login));
        }
        catch (DuplicateRecordException)
        {
            return Result<string>.Fail("Creation error: Cannot create a user that already created.");
        }
    }
}