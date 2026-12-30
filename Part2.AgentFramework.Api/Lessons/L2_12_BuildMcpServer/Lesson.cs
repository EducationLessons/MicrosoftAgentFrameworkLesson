// Ders 2.12 (MCP sunucusu yazma ve bir agent'tan kullanma): sunucuya giden HttpClient'ı kaydeder ve endpoint'leri /2-12 altında toplar.

namespace Part2.AgentFramework.Api.Lessons.L2_12_BuildMcpServer;

public static class Lesson
{
    public static void AddLesson212(this WebApplicationBuilder builder)
    {
        builder.Services.AddHttpClient<RoomsMcpServer>();
    }

    public static void MapLesson212(this WebApplication app)
    {
        RouteGroupBuilder lesson = app.MapGroup("/2-12");

        ListTools.Map(lesson);
        AskTheAgent.Map(lesson);
        ServerNotRunning.Map(lesson);
    }
}
