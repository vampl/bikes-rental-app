using BikeRentApi.Feature.Bikes;
using Microsoft.EntityFrameworkCore;

namespace BikeRentApi.Infrastructure;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Bike> Bikes { get; set; }
}
