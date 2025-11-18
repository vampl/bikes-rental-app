using BikesRental.API.Common;
using BikesRental.API.Features.Auth.Services;
using Microsoft.AspNetCore.Http.HttpResults;

namespace BikesRental.API.Features.Auth.Endpoints;

public static class Login
{
    public static void MapLogin(this RouteGroupBuilder group)
    {
        group.MapPost("/login", Handle)
            .WithSummary("Let's user to get into account")
            .AllowAnonymous();
    }

    public record Model(string Login, string Password);
    
    public record Request(Model Model);

    public record Response(string Token);

    private static Results<Ok<Response>, ProblemHttpResult> Handle(Request request, IAuthService authService)
    {
        Result<string> result = authService.Login(request.Model.Login, request.Model.Password);

        if (result.Value is null)
        {
            return TypedResults.Problem(
                "Login error: We are working onto fixing this problem",
                statusCode: StatusCodes.Status500InternalServerError);
        }

        return result.Success
            ? TypedResults.Ok(new Response(result.Value))
            : TypedResults.Problem(detail: result.Error);
    }
}
