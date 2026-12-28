// İki tool'u da olan bir agent'ın hangisini kullandığını ve cevabın ücretini gösterir.

using System.ClientModel.Primitives;
using System.Text.Json;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using Part2.AgentFramework.Api.Shared;

namespace Part2.AgentFramework.Api.Lessons.L2_10_WebSearchCodeInterpreter;

public static class ReadTheCost
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/read-the-cost", AskAsync);
    }

    private async static Task<ReadTheCostResponse> AskAsync(
        string question, [FromKeyedServices(ResponsesChatClient.Key)] IChatClient chatClient, CancellationToken cancellationToken)
    {
        // Bu agent'ta iki tool da vardır. Her soruda hangisinin gerektiğine model karar verir.
        AIAgent agent = chatClient
            .AsAIAgent(
                name: "Researcher",
                instructions: "Tek bir kısa cümleyle cevap ver. Bir tool'u yalnızca gerektiğinde kullan.",
                tools: [new HostedWebSearchTool(), new HostedCodeInterpreterTool()])
            .WithTelemetry();

        AgentResponse response = await agent.RunAsync(question, cancellationToken: cancellationToken);
        List<AIContent> contents = [.. response.Messages.SelectMany(message => message.Contents)];

        return new ReadTheCostResponse(
            response.Text,
            contents.OfType<WebSearchToolCallContent>().Count(),
            contents.OfType<CodeInterpreterToolCallContent>().Count(),
            response.Usage?.InputTokenCount,
            GetCost(response));
    }

    // OpenRouter, çağrının ücretini cevabına ekler. Ortak türlerde bunun için bir property yoktur,
    // bu yüzden bu metot onu sağlayıcının özgün cevabından okur.
    private static decimal? GetCost(AgentResponse response)
    {
        if (response.RawRepresentation is not ChatResponse { RawRepresentation: { } original })
        {
            return null;
        }

        using JsonDocument json = JsonDocument.Parse(ModelReaderWriter.Write(original));
        return json.RootElement.GetProperty("usage").TryGetProperty("cost", out JsonElement cost) ? cost.GetDecimal() : null;
    }
}

public record ReadTheCostResponse(string Answer, int WebSearches, int CodeRuns, long? InputTokens, decimal? CostInDollars);
