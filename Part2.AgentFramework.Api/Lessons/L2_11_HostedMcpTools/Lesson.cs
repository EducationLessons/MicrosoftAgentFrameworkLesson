// Ders 2.11 (Hosted MCP tool'ları): dersin kendi chat client'ını kaydeder ve endpoint'lerini /2-11 altında toplar.

namespace Part2.AgentFramework.Api.Lessons.L2_11_HostedMcpTools;

public static class Lesson
{
    public static void AddLesson211(this WebApplicationBuilder builder)
    {
        HostedMcpChatClient.Add(builder);
    }

    public static void MapLesson211(this WebApplication app)
    {
        RouteGroupBuilder lesson = app.MapGroup("/2-11");

        AskHostedServer.Map(lesson);
        ReadToolCalls.Map(lesson);
        WhoCallsTheServer.Map(lesson);
        ServerNotReachable.Map(lesson);
    }
}
