using BikesRental.API.Features.Bikes.Services;
using Microsoft.AspNetCore.Http.HttpResults;

namespace BikesRental.API.Features.Bikes.Endpoints;

public static class GetBikes
{
    public static void MapGetBikes(this RouteGroupBuilder group)
    {
        group.MapGet("/", handler: Handle)
            .WithSummary("Get all bikes")
            .AllowAnonymous();
    }
    
    public record Bike(Guid Id, string Model, string Availability);

    public record Response(List<Bike> Bikes);
    
    private static Ok<Response> Handle(IBikesService bikesService)
    {
        return TypedResults.Ok(
            new Response(
                bikesService.ReadAll()
                    .Select(
                        bike => new Bike(
                            Id: bike.Id,
                            Model: bike.Model,
                            Availability: bike.IsAvailable ? "Available" : "Rented"))
                    .ToList()));
    }
}
