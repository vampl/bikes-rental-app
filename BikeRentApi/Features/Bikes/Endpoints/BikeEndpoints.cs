using BikeRentApi.Features.Bikes.Models;
using BikeRentApi.Features.Bikes.Services;

namespace BikeRentApi.Features.Bikes.Endpoints;

public static class BikeEndpoints
{
    public record BikeModel(Guid Id, string Model, string IsAvailable, DateTimeOffset LastMaintenanceDate);
    public record Request(BikeModel Bike);
    
    public static void MapBikesEndpoint(this WebApplication app)
    {
        RouteGroupBuilder bikesEndpointsGroup = 
            app.MapGroup(prefix: "/api/bikes")
                .WithTags("Bikes")
                .WithDescription("A bikes-focused group to maintain all retrieval, creation and management for bikes.");

        // GET api/bikes/ - all
        bikesEndpointsGroup.MapGet(
                pattern: "/",
                handler: (IBikeService bikeService) =>
                {
                    return TypedResults.Ok(
                        bikeService.ReadAll()
                            .Select(
                                bike => new BikeModel(
                                    Id: bike.Id,
                                    Model: bike.Model,
                                    IsAvailable: bike.IsAvailable ? "Available" : "Rented",
                                    LastMaintenanceDate: bike.LastMaintenanceDate)));
                })
            .AllowAnonymous();

        // GET api/bikes/{id} - single
        bikesEndpointsGroup.MapGet(
                pattern: "/{bikeId:guid}",
                handler: (Guid bikeId, IBikeService bikeService) =>
                {
                    BikeDto bike = bikeService.ReadById(bikeId)!;

                    return TypedResults.Ok(new BikeModel(
                        Id: bike.Id,
                        Model: bike.Model,
                        IsAvailable: bike.IsAvailable ? "Available" : "Rented",
                        LastMaintenanceDate: bike.LastMaintenanceDate));
                })
            .AllowAnonymous();

        // POST api/bikes/ - create
        bikesEndpointsGroup.MapPost(
                pattern: "/",
                handler: (Request request, IBikeService bikeService) =>
                {
                    bikeService.Create(
                        new BikeDto
                        {
                            Model = request.Bike.Model,
                            IsAvailable = request.Bike.IsAvailable == "Available",
                            LastMaintenanceDate = request.Bike.LastMaintenanceDate
                        });

                    return TypedResults.Created("/api/bikes/", request.Bike);
                })
            .RequireAuthorization();
        
        // PUT api/bikes/ - update
        bikesEndpointsGroup.MapPut(
                pattern: "/", 
                handler: (Request request, IBikeService bikeService) => {
                    bikeService.Update(
                        new BikeDto
                        {
                            Id = request.Bike.Id,
                            Model = request.Bike.Model,
                            IsAvailable = request.Bike.IsAvailable == "Available",
                            LastMaintenanceDate = request.Bike.LastMaintenanceDate
                        });

                    return TypedResults.NoContent();
                })
            .RequireAuthorization();
        
        // DELETE api/bikes/{id} - remove
        bikesEndpointsGroup.MapDelete(
                pattern: "/{removeBikeId:guid}",
                handler: (Guid removeBikeId, IBikeService bikeService) =>
                {
                    bikeService.Remove(removeBikeId);

                    return TypedResults.NoContent();
                })
            .RequireAuthorization();
    }
}
