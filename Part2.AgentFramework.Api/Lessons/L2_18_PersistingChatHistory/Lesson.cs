// Ders 2.18 (Sohbet geçmişini kalıcı yapma): Redis'i, provider'ı ve agent'ı kaydeder, endpoint'leri /2-18 altında toplar.

namespace Part2.AgentFramework.Api.Lessons.L2_18_PersistingChatHistory;

public static class Lesson
{
    public static void AddLesson218(this WebApplicationBuilder builder)
    {
        // "cache", AppHost'taki Redis kaynağının adıdır. Health check yok: diğer dersler Redis olmadan da çalışmalıdır.
        builder.AddRedisClient("cache", settings => settings.DisableHealthChecks = true);

        builder.Services.AddSingleton<RedisChatHistoryProvider>();
        builder.Services.AddSingleton<HelpDeskAgent>();
    }

    public static void MapLesson218(this WebApplication app)
    {
        RouteGroupBuilder lesson = app.MapGroup("/2-18");

        StartChat.Map(lesson);
        ContinueChat.Map(lesson);
        ReadChat.Map(lesson);
        DeleteChat.Map(lesson);
    }
}
