// Ders 3.7 (kimlik, yetki ve konuşmaların ayrılması): endpoint'leri /3-07 altında toplar ve hepsini tek satırla korur.

namespace Part3.Publish.Api.Lessons.L3_07_SignInAndIsolation;

public static class Lesson
{
    public static void AddLesson307(this WebApplicationBuilder builder)
    {
        SignIn.Register(builder);
        ToolsByRole.Register(builder);
        PrivateChat.Register(builder);
        LimitPerUser.Register(builder);
    }

    public static void MapLesson307(this WebApplication app)
    {
        // Sıra önemlidir: önce kim çağırıyor, sonra ne yapabilir, sonra ne sıklıkla. Policy'si olmayan endpoint'leri etkilemez.
        app.UseAuthentication();
        app.UseAuthorization();
        app.UseRateLimiter();

        RouteGroupBuilder lesson = app.MapGroup("/3-07").RequireAuthorization(SignIn.EmployeePolicy);

        SignIn.Map(lesson);
        UserFromToken.Map(lesson);
        ToolsByRole.Map(lesson);
        PrivateChat.Map(lesson);
        LimitPerUser.Map(lesson);
    }
}
