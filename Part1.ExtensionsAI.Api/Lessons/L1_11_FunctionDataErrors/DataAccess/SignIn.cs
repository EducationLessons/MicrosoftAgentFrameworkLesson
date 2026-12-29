// Örneklerde kullanılacak oturum cookie'sini oluşturan endpoint'i tanımlar.

using System.Security.Claims;
using Microsoft.AspNetCore.Authentication.Cookies;

namespace Part1.ExtensionsAI.Api.Lessons.L1_11_FunctionDataErrors.DataAccess;

public static class SignIn
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapPost("/sign-in/{customerId}", CreateCookie);
    }

    // Yalnızca bu ders için: gerçek bir oturum açma önce parolayı kontrol eder.
    private static IResult CreateCookie(string customerId)
    {
        var identity = new ClaimsIdentity(
            [new Claim(ClaimTypes.NameIdentifier, customerId)],
            CookieAuthenticationDefaults.AuthenticationScheme);

        return Results.SignIn(new ClaimsPrincipal(identity), authenticationScheme: CookieAuthenticationDefaults.AuthenticationScheme);
    }
}
