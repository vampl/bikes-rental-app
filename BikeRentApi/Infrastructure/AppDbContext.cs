using Microsoft.EntityFrameworkCore;

namespace BikeRentApi.Infrastructure;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options);
