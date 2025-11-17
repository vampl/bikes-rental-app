using BikesRental.API.Features.Bikes.Data;
using BikesRental.API.Features.Bikes.Endpoints;
using BikesRental.API.Features.Bikes.Services;
using BikesRental.API.Infrastructure;
using Microsoft.EntityFrameworkCore;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

builder.Services.AddAuthorization();

builder.Services.AddDbContext<AppDbContext>(
    options => options.UseSqlServer(connectionString: builder.Configuration.GetConnectionString("Default")!));
builder.Services.AddScoped<IBikesRepository, BikesRepository>();

builder.Services.AddScoped<IBikesService, BikesService>();

builder.Services.AddOpenApi();

WebApplication app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapBikesEndpoint();

app.Run();