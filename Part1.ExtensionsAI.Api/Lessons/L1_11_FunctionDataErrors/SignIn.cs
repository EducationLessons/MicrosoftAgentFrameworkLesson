using System.Security.Claims;
using Microsoft.AspNetCore.Authentication.Cookies;

namespace Part1.ExtensionsAI.Api.Lessons.L1_11_FunctionDataErrors;

public static class SignIn
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapPost("/sign-in/{customerId}", CreateCookie);
    }

    // Only for this lesson: a real sign-in checks a password first.
    private static IResult CreateCookie(string customerId)
    {
        var identity = new ClaimsIdentity(
            [new Claim(ClaimTypes.NameIdentifier, customerId)],
            CookieAuthenticationDefaults.AuthenticationScheme);

        return Results.SignIn(new ClaimsPrincipal(identity), authenticationScheme: CookieAuthenticationDefaults.AuthenticationScheme);
    }
}
