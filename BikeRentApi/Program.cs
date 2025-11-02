using BikeRentApi.Features.Bikes.Data;
using BikeRentApi.Features.Bikes.Endpoints;
using BikeRentApi.Features.Bikes.Services;
using BikeRentApi.Infrastructure;
using Microsoft.EntityFrameworkCore;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

builder.Services.AddAuthorization();

builder.Services.AddDbContext<AppDbContext>(
    options => options.UseSqlServer(connectionString: builder.Configuration.GetConnectionString("Default")!));
builder.Services.AddScoped<IBikeRepository, BikeRepository>();

builder.Services.AddScoped<IBikeService, BikeService>();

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