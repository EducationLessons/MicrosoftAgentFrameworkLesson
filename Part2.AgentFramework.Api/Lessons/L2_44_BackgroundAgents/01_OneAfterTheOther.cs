// Karşılaştırma için: araştırmacı bir tool'dur ve ön planda çalışır; ana agent her cevabı sırayla bekler.

using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using Part2.AgentFramework.Api.Shared;

namespace Part2.AgentFramework.Api.Lessons.L2_44_BackgroundAgents;

public static class OneAfterTheOther
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/one-after-the-other", AskAsync);
    }

    private async static Task<IResult> AskAsync(string? question, IChatClient chatClient, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(question))
        {
            return Results.Problem("'question' sorgu parametresi zorunludur.", statusCode: StatusCodes.Status400BadRequest);
        }

        var archive = new CityArchive();
        AIAgent researcher = archive.CreateResearcher(chatClient);

        // Araştırmacı bir tool olarak verilir. Tool çağrıları varsayılan olarak birbirini bekler.
        AIAgent travelPlanner = chatClient
            .AsAIAgent(
                name: "TravelPlanner",
                instructions: "Sorudaki her şehir için CityResearcher'a ayrı ayrı sor. Yalnızca onun cevaplarını kullan. "
                    + "Sonunda şehirleri kısaca karşılaştır ve birini öner.",
                tools: [researcher.AsAIFunction()])
            .WithTelemetry();

        AgentResponse response = await travelPlanner.RunAsync(question, cancellationToken: cancellationToken);

        return Results.Ok(ResearchResult.From(response, archive));
    }
}
