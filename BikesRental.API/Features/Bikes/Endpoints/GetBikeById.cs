using BikesRental.API.Features.Bikes.Models;
using BikesRental.API.Features.Bikes.Services;
using Microsoft.AspNetCore.Http.HttpResults;

namespace BikesRental.API.Features.Bikes.Endpoints;

public static class GetBikeById
{
    public static void MapGetBikeById(this RouteGroupBuilder group)
    {
        group.MapGet("/{bikeId:guid}", handler: Handle)
            .WithSummary("Get certain bike by it's Id")
            .AllowAnonymous();
    }
    
    public record Bike(Guid Id, string Model, string Availability, DateTimeOffset LastMaintenanceDate);
    
    public record Response(Bike Bike);

    private static Results<Ok<Response>, NotFound<string>> Handle(Guid bikeId, IBikesService bikesService)
    {
        BikeDto? bike = bikesService.ReadById(bikeId);

        if (bike == null)
        {
            return TypedResults.NotFound("Reading error: Cannot find bike behind this Id");
        }

        return TypedResults.Ok(
            new Response(
                new Bike(
                    Id: bike.Id,
                    Model: bike.Model,
                    Availability: bike.IsAvailable ? "Available" : "Rented",
                    LastMaintenanceDate: bike.LastMaintenanceDate)));
    }
}
