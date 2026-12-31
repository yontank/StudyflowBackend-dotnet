using System.Security.Claims;
using Studyflow.DTO;

namespace Studyflow.Endpoints;

sealed class UserEndpoints
{
    public static void Map(IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/users").WithTags("User");

        group.MapGet("/me", whoami);
    }

    private static async Task<IResult> whoami(ClaimsPrincipal user, StudyflowContext db)
    {
        var userId = user.FindFirstValue("user_id");

        if (userId is null)
        {
            return TypedResults.Unauthorized();
        }

        var dbUser = await db.Users.FindAsync(new Guid(userId));

        if (dbUser is null)
        {
            return TypedResults.NotFound();
        }

        return TypedResults.Ok(
            new UserDto(
                Email: dbUser.Email,
                Id: dbUser.Id,
                IsActive: dbUser.IsActive,
                IsSuperuser: dbUser.isSuperuser,
                FullName: dbUser.FullName,
                Picture: dbUser.Picture
            )
        );
    }
}
