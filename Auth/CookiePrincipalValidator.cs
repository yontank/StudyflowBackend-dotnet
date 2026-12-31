using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;

namespace Studyflow.Auth;

public class CookiePrincipalValidator(StudyflowContext db) : CookieAuthenticationEvents
{
    public override async Task ValidatePrincipal(CookieValidatePrincipalContext context)
    {
        var userId = context.Principal?.FindFirst("user_id");

        var user = Guid.TryParse(userId?.Value, out var id) ? await db.Users.FindAsync(id) : null;

        var roleChanged =
            user is not null && user.isSuperuser != context.Principal!.IsInRole("superuser");

        if (user is null || !user.IsActive || roleChanged)
        {
            context.RejectPrincipal();
            await context.HttpContext.SignOutAsync(
                CookieAuthenticationDefaults.AuthenticationScheme
            );
        }
    }
}
