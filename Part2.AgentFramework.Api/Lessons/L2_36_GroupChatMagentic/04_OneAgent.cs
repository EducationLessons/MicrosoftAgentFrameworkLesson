// Karşılaştırma: aynı soruyu aynı tool'larla tek bir agent cevaplar.

using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using Part2.AgentFramework.Api.Shared;

namespace Part2.AgentFramework.Api.Lessons.L2_36_GroupChatMagentic;

public static class OneAgent
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/one-agent", RunAsync);
    }

    private async static Task<SingleAnswer> RunAsync(string question, IChatClient chatClient, CancellationToken cancellationToken)
    {
        using var meter = new UsageMeter(chatClient);

        // Aynı model ve aynı iki tool, ama ekip ve manager yok.
        AIAgent clerk = meter.AsAIAgent(
            name: "ShopClerk",
            instructions: "Bir online mağazanın çalışanlarının sorularını cevaplıyorsun. Tool'larını kullan. İki kısa cümleyle cevap ver.",
            tools: [AIFunctionFactory.Create(ShopData.FindOrder), AIFunctionFactory.Create(ShopData.FindStock)]).WithTelemetry();

        AgentResponse response = await clerk.RunAsync(question, cancellationToken: cancellationToken);

        return new SingleAnswer(response.Text, meter.Total);
    }
}

public record SingleAnswer(string Answer, Usage Usage);
