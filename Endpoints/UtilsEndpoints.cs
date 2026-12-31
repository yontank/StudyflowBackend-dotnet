namespace Studyflow.Endpoints;

sealed class UtilsEndpoints
{
    public static void Map(IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/utils").WithTags("utils");

        group.MapGet("/health-check", healthCheck).AllowAnonymous();
    }

    private static IResult healthCheck()
    {
        return TypedResults.Ok(true);
    }
}
