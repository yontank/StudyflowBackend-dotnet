using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Google;

namespace Studyflow.Endpoints;

sealed class Account
{
    public static void Map(IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/account").WithTags("account");

        group.MapGet("/login", login).AllowAnonymous();
        group.MapPost("/logout", logout);

    }

    private static IResult login()
    {
        var props = new AuthenticationProperties { RedirectUri = "/api/v1/users/me" };
        return TypedResults.Challenge(props, [GoogleDefaults.AuthenticationScheme]);

    }
    private static IResult logout()
    {
        return TypedResults.SignOut();
    }

}
