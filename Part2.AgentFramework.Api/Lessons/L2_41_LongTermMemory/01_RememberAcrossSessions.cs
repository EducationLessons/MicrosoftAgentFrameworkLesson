// Her istekte yeni bir session açar; agent, önceki session'larda söylenenleri vector store'dan bulur.

using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.VectorData;
using Part2.AgentFramework.Api.Shared;

namespace Part2.AgentFramework.Api.Lessons.L2_41_LongTermMemory;

public static class RememberAcrossSessions
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapPost("/remember-across-sessions", ChatAsync);
    }

    private async static Task<IResult> ChatAsync(
        string? userId, string? message, [FromKeyedServices("memory")] VectorStore vectorStore,
        IChatClient chatClient, ILoggerFactory loggerFactory, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(userId) || string.IsNullOrWhiteSpace(message))
        {
            return Results.Problem("'userId' ve 'message' sorgu parametreleri zorunludur.", statusCode: StatusCodes.Status400BadRequest);
        }

        string sessionId = Guid.NewGuid().ToString("N");

        // 1536, text-embedding-3-small modelinin vektör boyutudur.
        using var memory = new ChatHistoryMemoryProvider(
            vectorStore,
            collectionName: "chat-history",
            vectorDimensions: 1536,
            _ => new ChatHistoryMemoryProvider.State(
                // Her mesaj bu iki etiketle kaydedilir.
                storageScope: new ChatHistoryMemoryProviderScope { UserId = userId, SessionId = sessionId },
                // Arama session'a bakmaz: bu kullanıcının tüm session'larında arar.
                searchScope: new ChatHistoryMemoryProviderScope { UserId = userId }),
            loggerFactory: loggerFactory);

        AIAgent agent = chatClient
            .AsAIAgent(new ChatClientAgentOptions
            {
                Name = "PetShopAssistant",
                ChatOptions = new ChatOptions { Instructions = "Bir evcil hayvan mağazasının asistanısın. Tek bir kısa cümleyle cevap ver. Bilmediğin bir şeyi uydurma." },
                AIContextProviders = [memory]
            })
            .WithTelemetry();

        // Yeni bir session: konuşma geçmişi boş. Agent'ın bildiği her şey vector store'dan gelir.
        AgentSession session = await agent.CreateSessionAsync(cancellationToken);
        AgentResponse response = await agent.RunAsync(message, session, cancellationToken: cancellationToken);

        return Results.Ok(new RememberAcrossSessionsResponse(sessionId, response.Text));
    }
}

public record RememberAcrossSessionsResponse(string SessionId, string Answer);
