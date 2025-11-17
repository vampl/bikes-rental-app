namespace BikesRental.API.Features.Bikes.Endpoints;

public static class BikesEndpoints
{
    public static void MapBikesEndpoint(this WebApplication app)
    {
        RouteGroupBuilder bikesEndpointsGroup = 
            app.MapGroup(prefix: "/api/bikes")
                .WithTags("Bikes")
                .WithDescription("A bikes-focused group to maintain all retrieval, creation and management for bikes.");

        // GET api/bikes/ - all
        bikesEndpointsGroup.MapGetBikes();

        // GET api/bikes/{id} - single
        bikesEndpointsGroup.MapGetBikeById();

        // POST api/bikes/ - create
        bikesEndpointsGroup.MapPostBike();
        
        // PUT api/bikes/ - update
        bikesEndpointsGroup.MapPutBike();
        
        // DELETE api/bikes/{id} - remove
        bikesEndpointsGroup.MapDeleteBike();
    }
}
