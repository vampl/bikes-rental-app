using BikesRental.API.Common;
using BikesRental.API.Features.Bikes.Models;
using BikesRental.API.Features.Bikes.Services;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace BikesRental.API.Features.Bikes.Endpoints;

public static class PostBike
{
    public static void MapPostBike(this RouteGroupBuilder group)
    {
        group.MapPost("/", handler: Handle)
            .WithSummary("Creates a new bike for a rent")
            .RequireAuthorization();
    }
    
    public record Bike(Guid Id, string Model, string Availability, DateTimeOffset LastMaintenanceDate);

    public record Request(Bike Bike);
    
    public record Response(Guid Id);
    
    private static Results<Created<Response>, Conflict<string>> Handle([FromBody] Request request, IBikesService bikesService)
    {
        BikeDto bike = new()
        {
            Model = request.Bike.Model,
            IsAvailable = request.Bike.Availability.Equals("available", StringComparison.CurrentCultureIgnoreCase),
            LastMaintenanceDate = request.Bike.LastMaintenanceDate
        };
        
        Result<BikeDto> result = bikesService.Create(bike);

        return result.Success
            ? TypedResults.Created("/api/bikes/", new Response(bike.Id))
            : TypedResults.Conflict(result.Error);
    }
}
