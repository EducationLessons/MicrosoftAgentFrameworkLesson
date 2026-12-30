// Ders 2.25 (MCP tool çağrılarını kurallarla denetleme): sunucuya giden HttpClient'ı kaydeder ve endpoint'leri /2-25 altında toplar.

namespace Part2.AgentFramework.Api.Lessons.L2_25_GoverningMcpCalls;

public static class Lesson
{
    public static void AddLesson225(this WebApplicationBuilder builder)
    {
        builder.Services.AddHttpClient<GovernedMcpServer>();
    }

    public static void MapLesson225(this WebApplication app)
    {
        RouteGroupBuilder lesson = app.MapGroup("/2-25");

        AllowOrDeny.Map(lesson);
        ArgumentRule.Map(lesson);
        ScanDescription.Map(lesson);
    }
}
