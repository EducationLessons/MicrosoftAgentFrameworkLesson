// Aynı aramaya bir Cypher sorgusu ekler: bulunan her node'dan ilişkileri izler ve onları da modele verir.

using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using Neo4j.AgentFramework.GraphRAG;
using Neo4j.Driver;
using Part2.AgentFramework.Api.Shared;

namespace Part2.AgentFramework.Api.Lessons.L2_49_GraphRag;

public static class FollowRelations
{
    private const string Instructions =
        """
        Küçük bir yazılım ajansının projeleri hakkındaki soruları cevaplıyorsun. Bir ya da iki kısa cümle kullan.
        Yalnızca sana verilen knowledge graph bilgisini kullan. Cevap orada yoksa bilmediğini söyle.
        """;

    // Provider bu sorguyu vector search'ün arkasına ekler. "node" bulunan node'dur, "score" benzerlik puanıdır.
    // Her ilişki "Elif Kaya WORKS_ON Liman Sipariş" gibi bir cümleye dönüşür.
    private const string RetrievalQuery =
        """
        OPTIONAL MATCH (node)-[relation]-()
        RETURN node.text AS text, score,
               collect(startNode(relation).name + ' ' + type(relation) + ' ' + endNode(relation).name) AS relations
        ORDER BY score DESC
        """;

    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/follow-relations", AskAsync);
    }

    private async static Task<FollowRelationsResponse> AskAsync(
        string question,
        IDriver driver,
        [FromKeyedServices("graph-embeddings")] IEmbeddingGenerator<string, Embedding<float>> generator,
        IChatClient chatClient,
        CancellationToken cancellationToken)
    {
        // 02 ile tek fark RetrievalQuery'dir: index, soru ve TopK aynıdır.
        await using var provider = new Neo4jContextProvider(driver, new Neo4jContextProviderOptions
        {
            IndexName = ProjectGraph.IndexName,
            IndexType = IndexType.Vector,
            EmbeddingGenerator = generator,
            TopK = 3,
            RetrievalQuery = RetrievalQuery,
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

        return new FollowRelationsResponse(response.Text, ProvidedContext.Read(agent, session));
    }
}

public record FollowRelationsResponse(string Answer, string[] Context);
