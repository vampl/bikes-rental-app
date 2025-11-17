using BikesRental.API.Common;
using BikesRental.API.Features.Bikes.Models;
using BikesRental.API.Features.Bikes.Services;
using Microsoft.AspNetCore.Http.HttpResults;

namespace BikesRental.API.Features.Bikes.Endpoints;

public static class DeleteBike
{
    public static void MapDeleteBike(this RouteGroupBuilder group)
    {
        group.MapDelete("/{removeBikeId:guid}", handler: Handle)
            .WithSummary("Removes an existing rent bike")
            .RequireAuthorization();
    }
    
    private static Results<NoContent, NotFound<string>> Handle(Guid removeBikeId, IBikeService bikeService)
    {
        Result<BikeDto> result = bikeService.Remove(removeBikeId);

        return result.Success
            ? TypedResults.NoContent()
            : TypedResults.NotFound(result.Error);
    }
}
