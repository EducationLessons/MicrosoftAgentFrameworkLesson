// Agent'ın kalıcı tool'u ile yalnızca tek bir çalıştırma için eklenen tool arasındaki farkı gösterir.

using System.ComponentModel;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using Part2.AgentFramework.Api.Shared;

namespace Part2.AgentFramework.Api.Lessons.L2_08_FunctionTools;

public static class AgentOrRunTools
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/agent-or-run-tools", RunTwiceAsync);
    }

    private async static Task<IResult> RunTwiceAsync(string? question, IChatClient chatClient, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(question))
        {
            return Results.Problem("'question' sorgu parametresi zorunludur.", statusCode: StatusCodes.Status400BadRequest);
        }

        // Bu tool agent'a aittir. Her çalıştırmada bulunur.
        AIAgent agent = chatClient
            .AsAIAgent(
                name: "OfficeAssistant",
                instructions: "Ofisle ilgili soruları bir ya da iki kısa cümleyle cevapla. Yalnızca tool'ların döndürdüğü bilgileri kullan.",
                tools: [AIFunctionFactory.Create(GetRoomFloor)])
            .WithTelemetry();

        // Bu tool tek bir çalıştırma için eklenir. Agent'ın kendi tool'u kullanılabilir kalır.
        var options = new ChatClientAgentRunOptions(new ChatOptions
        {
            Tools = [AIFunctionFactory.Create(GetGuestWifiCode)]
        });

        AgentResponse withRunTool = await agent.RunAsync(question, options: options, cancellationToken: cancellationToken);

        // Sonraki çalıştırmada yine yalnızca agent'ın tool'u vardır.
        AgentResponse withoutRunTool = await agent.RunAsync(question, cancellationToken: cancellationToken);

        return Results.Ok(new AgentOrRunToolsResponse(RunResult.From(withRunTool), RunResult.From(withoutRunTool)));
    }

    [Description("Bir toplantı odasının katını döndürür; oda yoksa null döndürür.")]
    private static int? GetRoomFloor([Description("Oda adı, örneğin Göl")] string room) => room switch
    {
        "Göl" => 1,
        "Orman" => 2,
        "Liman" => 3,
        _ => null
    };

    private const string GuestWifiCode = "GREEN-TEA-42";

    [Description("Misafirler için bugünkü Wi-Fi kodunu döndürür.")]
    private static string GetGuestWifiCode() => GuestWifiCode;
}

public record AgentOrRunToolsResponse(RunResult WithRunTool, RunResult WithoutRunTool);
