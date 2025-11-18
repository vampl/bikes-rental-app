using BikesRental.API.Common;
using BikesRental.API.Features.Bikes.Models;
using BikesRental.API.Features.Bikes.Services;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace BikesRental.API.Features.Bikes.Endpoints;

public static class PutBike
{
    public static void MapPutBike(this RouteGroupBuilder group)
    {
        group.MapPut("/", handler: Handle)
            .WithSummary("Updates an existing rent bike")
            .RequireAuthorization();
    }
    
    public record Bike(Guid Id, string Model, string Availability, DateTimeOffset LastMaintenanceDate);

    public record Request(Bike Bike);
    
    private static Results<NoContent, NotFound<string>> Handle([FromBody] Request request, IBikesService bikesService)
    {
        BikeDto bike = new()
        {
            Id =  request.Bike.Id,
            Model = request.Bike.Model,
            IsAvailable = request.Bike.Availability.Equals("available", StringComparison.CurrentCultureIgnoreCase),
            LastMaintenanceDate = request.Bike.LastMaintenanceDate
        };
        
        Result<BikeDto> result = bikesService.Update(bike);

        return result.Success
            ? TypedResults.NoContent()
            : TypedResults.NotFound(result.Error);
    }
}
