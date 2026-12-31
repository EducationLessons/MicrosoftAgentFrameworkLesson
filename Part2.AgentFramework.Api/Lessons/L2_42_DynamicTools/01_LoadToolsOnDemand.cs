// Agent tek bir tool ile başlar; bu tool çalışma sırasında bir grup tool'u daha ekler.

using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using Part2.AgentFramework.Api.Shared;

namespace Part2.AgentFramework.Api.Lessons.L2_42_DynamicTools;

public static class LoadToolsOnDemand
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/load-tools-on-demand", AskAsync);
    }

    private async static Task<IResult> AskAsync(string? question, IChatClient chatClient, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(question))
        {
            return Results.Problem("'question' sorgu parametresi zorunludur.", statusCode: StatusCodes.Status400BadRequest);
        }

        // Her model çağrısının hangi tool'larla gittiğini kaydeder.
        var log = new ModelCallLog();

        // Mağazanın yirmi tool'u var, ama agent yalnızca loader tool ile başlar.
        AIAgent agent = log.Wrap(chatClient)
            .AsAIAgent(
                name: "StoreAssistant",
                instructions: """
                    Bir internet mağazasının müşterilerine yardım et. Bir ya da iki kısa cümleyle cevap ver. Yalnızca tool'ların döndürdüğü bilgileri kullan.
                    Tek bir tool ile başlarsın. Bir soru elinde olmayan bir tool gerektirdiğinde önce LoadTools'u çağır. Tool gerektirmeyen sorularda hiçbir grup yükleme.
                    """,
                tools: [ToolLoader.Tool])
            .WithTelemetry();

        AgentResponse response = await agent.RunAsync(question, cancellationToken: cancellationToken);

        return Results.Ok(new LoadToolsOnDemandResponse(response.Text, log.Calls));
    }
}

public record LoadToolsOnDemandResponse(string Answer, IReadOnlyList<ModelCall> ModelCalls);
