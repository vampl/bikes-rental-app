using System.Reflection;
using BikesRental.API.Features.Auth.Entities;
using BikesRental.API.Features.Bikes.Entities;
using Microsoft.EntityFrameworkCore;

namespace BikesRental.API.Infrastructure;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Bike> Bikes { get; set; }
    
    public DbSet<User> Users { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        
        base.OnModelCreating(modelBuilder);
    }
}
