namespace BikeRentApi.Feature.Bikes;

public static class BikeEndpoints
{
    public static void MapBikesEndpoint(this WebApplication app)
    {
        RouteGroupBuilder bikesEndpointsGroup = 
            app.MapGroup(prefix: "/api/bikes")
                .WithTags("Bikes")
                .WithDescription("A bikes-focused group to maintain all retrieval, creation and management for bikes.");

        // GET api/bikes/ - all
        bikesEndpointsGroup.MapGet(
                pattern: "/",
                handler: () => TypedResults.Empty)
            .AllowAnonymous();

        // GET api/bikes/{id} - single
        bikesEndpointsGroup.MapGet(
                pattern: "/{id:guid}",
                handler: (Guid id) => TypedResults.Empty)
            .AllowAnonymous();

        // POST api/bikes/ - create
        bikesEndpointsGroup.MapPost(
                pattern: "/", 
                handler: () => TypedResults.Empty)
            .RequireAuthorization();
        
        // PUT api/bikes/ - edit
        bikesEndpointsGroup.MapPut(
                pattern: "/", 
                handler: () => TypedResults.Empty)
            .RequireAuthorization();
        
        // DELETE api/bikes/{id} - remove
        bikesEndpointsGroup.MapDelete(
                pattern: "/{id:guid}",
                handler: (Guid id) => TypedResults.Empty)
            .RequireAuthorization();
    }
}
