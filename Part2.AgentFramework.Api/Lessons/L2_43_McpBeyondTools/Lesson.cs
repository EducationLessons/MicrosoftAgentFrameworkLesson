// Ders 2.43 (tool'ların ötesinde MCP: resource, prompt, elicitation ve yetkilendirme): sunucuya giden HttpClient'ı kaydeder ve endpoint'leri /2-43 altında toplar.

namespace Part2.AgentFramework.Api.Lessons.L2_43_McpBeyondTools;

public static class Lesson
{
    public static void AddLesson243(this WebApplicationBuilder builder)
    {
        builder.Services.AddHttpClient<BookingMcpServer>();
    }

    public static void MapLesson243(this WebApplication app)
    {
        RouteGroupBuilder lesson = app.MapGroup("/2-43");

        ReadResources.Map(lesson);
        UsePrompt.Map(lesson);
        Elicitation.Map(lesson);
        AuthorizationHeader.Map(lesson);
    }
}
