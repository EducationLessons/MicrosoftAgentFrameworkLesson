// Agent'a, servisleri dependency injection ile alan bir sınıfın metotlarını tool olarak verir.

using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using Part2.AgentFramework.Api.Shared;

namespace Part2.AgentFramework.Api.Lessons.L2_08_FunctionTools;

public static class ToolsFromAClass
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/tools-from-a-class", AskAsync);
    }

    // ASP.NET Core, RoomTools'u oluşturur ve ona gereken servisleri verir.
    private async static Task<RunResult> AskAsync(string question, RoomTools roomTools, IChatClient chatClient, CancellationToken cancellationToken)
    {
        AIAgent agent = chatClient
            .AsAIAgent(
                name: "RoomAssistant",
                instructions: "İnsanlara toplantı odaları konusunda yardım et. Bir ya da iki kısa cümleyle cevap ver. Yalnızca tool'ların döndürdüğü bilgileri kullan.",
                tools: roomTools.CreateTools())
            .WithTelemetry();

        AgentResponse response = await agent.RunAsync(question, cancellationToken: cancellationToken);

        return RunResult.From(response);
    }
}
