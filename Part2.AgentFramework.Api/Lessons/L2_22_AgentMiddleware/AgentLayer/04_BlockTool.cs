// Function call middleware'i ile bir tool'un çalışmasını engeller.

using System.ComponentModel;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using Part2.AgentFramework.Api.Shared;

namespace Part2.AgentFramework.Api.Lessons.L2_22_AgentMiddleware.AgentLayer;

public static class BlockTool
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/block-tool", AskAsync);
    }

    private async static Task<BlockToolResponse> AskAsync(string question, IChatClient chatClient, CancellationToken cancellationToken)
    {
        var toolCalls = new List<string>();

        AIAgent agent = chatClient
            .AsAIAgent(
                name: "BookingHelper",
                instructions: "Sinema ziyaretçilerine tool'larla yardım et. Kullanıcı bir işlem isterse ilgili tool'u hemen çağır. Tek bir kısa cümleyle cevap ver.",
                tools: [AIFunctionFactory.Create(CinemaAgent.GetShowTimes), AIFunctionFactory.Create(CancelBooking)])
            .AsBuilder()
            .Use(async (_, context, next, token) =>
            {
                if (context.Function.Name == nameof(CancelBooking))
                {
                    // next çağrılmaz, bu yüzden tool çalışmaz. Model, tool'un sonucu olarak bu metni alır.
                    toolCalls.Add($"{context.Function.Name}: engellendi");
                    return "Bu sohbette rezervasyon iptal edilemez. Ziyaretçi gişeye gitmelidir.";
                }

                toolCalls.Add($"{context.Function.Name}: çalıştı");
                return await next(context, token);
            })
            .Build()
            .WithTelemetry();

        AgentResponse response = await agent.RunAsync(question, cancellationToken: cancellationToken);

        return new BlockToolResponse(response.Text, toolCalls);
    }

    [Description("Bir rezervasyonu iptal eder.")]
    private static string CancelBooking([Description("Rezervasyon kodu")] string code) => $"{code} iptal edildi.";
}

public record BlockToolResponse(string Answer, IReadOnlyList<string> ToolCalls);
