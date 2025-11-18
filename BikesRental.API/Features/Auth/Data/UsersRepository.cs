using BikesRental.API.Features.Auth.Entities;
using BikesRental.API.Features.Bikes.Exceptions;
using BikesRental.API.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace BikesRental.API.Features.Auth.Data;

public class UsersRepository(AppDbContext context) : IUsersRepository
{
    public User? GetByLogin(string login)
    {
        return context.Users
            .AsNoTracking()
            .FirstOrDefault(user => user.Login == login);
    }

    public void Add(User newUser)
    {
        if (context.Users.Any(user => user.Id == newUser.Id))
        {
            throw new DuplicateRecordException(
                $"{nameof(AppContext)}.{nameof(context.Users)} already contains record behind {newUser.Id}");
        }
        
        context.Users.Add(newUser);
        
        context.SaveChanges();
    }
}
