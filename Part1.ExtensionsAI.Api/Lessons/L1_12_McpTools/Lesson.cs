// Ders 1.12 (MCP tool'ları): tool çalıştıran istemciyi kaydeder ve dersin endpoint'lerini /1-12 altında toplar.

using Microsoft.Extensions.AI;

namespace Part1.ExtensionsAI.Api.Lessons.L1_12_McpTools;

public static class Lesson
{
    public static void AddLesson112(this WebApplicationBuilder builder)
    {
        // Ortak chat client ve tool'ları çalıştıran döngü.
        builder.Services.AddKeyedChatClient("mcp-tools", services => services.GetRequiredService<IChatClient>())
            .UseFunctionInvocation();
    }

    public static void MapLesson112(this WebApplication app)
    {
        RouteGroupBuilder lesson = app.MapGroup("/1-12");

        ListTools.Map(lesson);
        AskWithTools.Map(lesson);
        AllowedTools.Map(lesson);
        ServerNotReachable.Map(lesson);
    }
}
