namespace BikesRental.API.Features.Auth.Endpoints;

public static class AuthEndpoints
{
    public static void MapAuthEndpoints(this WebApplication app)
    {
        RouteGroupBuilder? group = 
            app.MapGroup(prefix: "/api/auth")
                .WithTags("Auth")
                .WithDescription("A authentication-focused group to maintain login and register for user.");
        
        // POST api/auth/login - login
        group.MapLogin();
        
        // POST api/auth/register - register
        group.MapRegister();
    }
}
