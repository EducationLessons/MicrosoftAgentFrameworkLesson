// Aynı soruyu web araması olmadan ve web aramasıyla sorar.

using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using Part2.AgentFramework.Api.Shared;

namespace Part2.AgentFramework.Api.Lessons.L2_10_WebSearchCodeInterpreter;

public static class SearchTheWeb
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/search-the-web", AskBothAsync);
    }

    private async static Task<IResult> AskBothAsync(
        string? question, [FromKeyedServices(ResponsesChatClient.Key)] IChatClient chatClient, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(question))
        {
            return Results.Problem("'question' sorgu parametresi zorunludur.", statusCode: StatusCodes.Status400BadRequest);
        }

        // Bu agent yalnızca modelinin eğitiminden gelen bilgiye sahiptir.
        AIAgent offline = chatClient
            .AsAIAgent(name: "OfflineHelper", instructions: "Tek bir kısa cümleyle cevap ver.")
            .WithTelemetry();

        // Bu tool'un kodu yoktur. Sağlayıcıya yalnızca "bu cevap için web'de arama yapabilirsin" der.
        AIAgent online = chatClient
            .AsAIAgent(
                name: "WebHelper",
                instructions: "Web'de arama yap, sonra tek bir kısa cümleyle cevap ver.",
                tools: [new HostedWebSearchTool()])
            .WithTelemetry();

        AgentResponse withoutSearch = await offline.RunAsync(question, cancellationToken: cancellationToken);
        AgentResponse withSearch = await online.RunAsync(question, cancellationToken: cancellationToken);

        return Results.Ok(new SearchTheWebResponse(withoutSearch.Text, withSearch.Text));
    }
}

public record SearchTheWebResponse(string WithoutSearch, string WithSearch);
