// Ders 1.11 (Function'larda veri ve hatalar): oturum servislerini kaydeder ve dersin endpoint'lerini /1-11 altında toplar.

using Microsoft.AspNetCore.Authentication.Cookies;
using Part1.ExtensionsAI.Api.Lessons.L1_11_FunctionDataErrors.DataAccess;
using Part1.ExtensionsAI.Api.Lessons.L1_11_FunctionDataErrors.ErrorHandling;

namespace Part1.ExtensionsAI.Api.Lessons.L1_11_FunctionDataErrors;

public static class Lesson
{
    public static void AddLesson111(this WebApplicationBuilder builder)
    {
        builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme).AddCookie();
        builder.Services.AddAuthorization();

        builder.Services.AddHttpContextAccessor();
        builder.Services.AddScoped<CurrentCustomer>();
        builder.Services.AddSingleton<OrderStore>();
    }

    public static void MapLesson111(this WebApplication app)
    {
        RouteGroupBuilder lesson = app.MapGroup("/1-11");

        SignIn.Map(lesson);
        UserIdFromModel.Map(lesson);
        UserIdFromSignIn.Map(lesson);
        ServicesInTool.Map(lesson);
        CancelTool.Map(lesson);
        WrongArguments.Map(lesson);
        DefaultError.Map(lesson);
        DetailedErrors.Map(lesson);
        SafeErrors.Map(lesson);
    }
}
