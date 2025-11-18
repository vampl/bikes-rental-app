using BikesRental.API.Features.Auth.Entities;

namespace BikesRental.API.Features.Auth.Data;

public interface IUsersRepository
{
    User? GetByLogin(string login);
    
    void Add(User newUser);
}