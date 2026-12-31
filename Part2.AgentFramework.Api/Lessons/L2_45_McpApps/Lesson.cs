// Ders 2.45 (MCP Apps: tool'lardan etkileşimli UI): sunucuya giden HttpClient'ı kaydeder ve endpoint'leri /2-45 altında toplar.

namespace Part2.AgentFramework.Api.Lessons.L2_45_McpApps;

public static class Lesson
{
    public static void AddLesson245(this WebApplicationBuilder builder)
    {
        builder.Services.AddHttpClient<ScheduleMcpServer>();
    }

    public static void MapLesson245(this WebApplication app)
    {
        RouteGroupBuilder lesson = app.MapGroup("/2-45");

        ToolWithUi.Map(lesson);
        ReadUiResource.Map(lesson);
        CallTheTool.Map(lesson);
        AskTheAgent.Map(lesson);
    }
}
