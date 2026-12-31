// Yalnızca vector search yapan bir agent gösterir: soruya benzeyen metinleri bulur, ama ilişkileri göremez.

using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using Neo4j.AgentFramework.GraphRAG;
using Neo4j.Driver;
using Part2.AgentFramework.Api.Shared;

namespace Part2.AgentFramework.Api.Lessons.L2_49_GraphRag;

public static class VectorSearchOnly
{
    private const string Instructions =
        """
        Küçük bir yazılım ajansının projeleri hakkındaki soruları cevaplıyorsun. Bir ya da iki kısa cümle kullan.
        Yalnızca sana verilen knowledge graph bilgisini kullan. Cevap orada yoksa bilmediğini söyle.
        """;

    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/vector-search-only", AskAsync);
    }

    private async static Task<IResult> AskAsync(
        string? question,
        IDriver driver,
        [FromKeyedServices("graph-embeddings")] IEmbeddingGenerator<string, Embedding<float>> generator,
        IChatClient chatClient,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(question))
        {
            return Results.Problem("'question' sorgu parametresi zorunludur.", statusCode: StatusCodes.Status400BadRequest);
        }

        // Provider her çalıştırmadan önce sorunun vektörünü oluşturur ve index'te en benzer üç node'u arar.
        // RetrievalQuery yok: modele yalnızca bu node'ların metni gider.
        await using var provider = new Neo4jContextProvider(driver, new Neo4jContextProviderOptions
        {
            IndexName = ProjectGraph.IndexName,
            IndexType = IndexType.Vector,
            EmbeddingGenerator = generator,
            TopK = 3,
            ContextPrompt = "Knowledge graph bilgisi:"
        });

        AIAgent agent = chatClient
            .AsAIAgent(new ChatClientAgentOptions
            {
                Name = "ProjectAssistant",
                ChatOptions = new ChatOptions { Instructions = Instructions },
                AIContextProviders = [provider]
            })
            .WithTelemetry();

        AgentSession session = await agent.CreateSessionAsync(cancellationToken);
        AgentResponse response = await agent.RunAsync(question, session, cancellationToken: cancellationToken);

        return Results.Ok(new VectorSearchOnlyResponse(response.Text, ProvidedContext.Read(agent, session)));
    }
}

public record VectorSearchOnlyResponse(string Answer, string[] Context);
