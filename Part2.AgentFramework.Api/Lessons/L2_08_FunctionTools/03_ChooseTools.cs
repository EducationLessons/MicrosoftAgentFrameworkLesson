// Aynı tool'lara sahip iki agent'ın, talimatlarına göre farklı tool'lar seçtiğini gösterir.

using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using Part2.AgentFramework.Api.Shared;

namespace Part2.AgentFramework.Api.Lessons.L2_08_FunctionTools;

public static class ChooseTools
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/choose-tools", AskBothAsync);
    }

    private async static Task<ChooseToolsResponse> AskBothAsync(string question, RoomTools roomTools, IChatClient chatClient, CancellationToken cancellationToken)
    {
        // İki agent da aynı modele ve aynı üç tool'a sahiptir.
        AIAgent roomAssistant = chatClient
            .AsAIAgent(
                name: "RoomAssistant",
                instructions: "İnsanlara toplantı odaları konusunda yardım et. Bir ya da iki kısa cümleyle cevap ver. Yalnızca tool'ların döndürdüğü bilgileri kullan.",
                tools: roomTools.CreateTools())
            .WithTelemetry();

        // Yalnızca bu agent'ın ikinci bir tool gerektiren bir kuralı vardır.
        AIAgent videoCallPlanner = chatClient
            .AsAIAgent(
                name: "VideoCallPlanner",
                instructions: """
                    İnsanlara toplantı odaları konusunda yardım et. Bir ya da iki kısa cümleyle cevap ver. Yalnızca tool'ların döndürdüğü bilgileri kullan.
                    Her toplantı görüntülü görüşmedir. Önce ekipmanı kontrol et ve yalnızca kamerası olan odaları öner.
                    """,
                tools: roomTools.CreateTools())
            .WithTelemetry();

        AgentResponse simple = await roomAssistant.RunAsync(question, cancellationToken: cancellationToken);
        AgentResponse withRule = await videoCallPlanner.RunAsync(question, cancellationToken: cancellationToken);

        return new ChooseToolsResponse(RunResult.From(simple), RunResult.From(withRule));
    }
}

public record ChooseToolsResponse(RunResult RoomAssistant, RunResult VideoCallPlanner);
