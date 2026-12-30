// Aynı soruyu iki arama kapsamıyla sorar: kullanıcının tüm session'ları ve yalnızca bu session.

using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.VectorData;
using Part2.AgentFramework.Api.Shared;

namespace Part2.AgentFramework.Api.Lessons.L2_41_LongTermMemory;

public static class StorageAndSearchScope
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/storage-and-search-scope", CompareAsync);
    }

    private async static Task<StorageAndSearchScopeResponse> CompareAsync(
        string userId, string question, [FromKeyedServices("memory")] VectorStore vectorStore,
        IChatClient chatClient, ILoggerFactory loggerFactory, CancellationToken cancellationToken)
    {
        string wholeUser = await AskAsync(new ChatHistoryMemoryProviderScope { UserId = userId });

        // Arama kapsamı verilmezse kayıt kapsamı kullanılır. Onda SessionId de var, yani yeni bir session hiçbir şey bulamaz.
        string thisSessionOnly = await AskAsync(null);

        return new StorageAndSearchScopeResponse(wholeUser, thisSessionOnly);

        async Task<string> AskAsync(ChatHistoryMemoryProviderScope? searchScope)
        {
            // İkisi de aynı şekilde kaydeder: kullanıcı ve yeni bir session. Fark yalnızca nerede aradıklarıdır.
            var storageScope = new ChatHistoryMemoryProviderScope { UserId = userId, SessionId = Guid.NewGuid().ToString("N") };

            using var memory = new ChatHistoryMemoryProvider(
                vectorStore,
                collectionName: "chat-history",
                vectorDimensions: 1536,
                _ => new ChatHistoryMemoryProvider.State(storageScope, searchScope),
                loggerFactory: loggerFactory);

            AIAgent agent = chatClient
                .AsAIAgent(new ChatClientAgentOptions
                {
                    Name = "PetShopAssistant",
                    ChatOptions = new ChatOptions { Instructions = "Bir evcil hayvan mağazasının asistanısın. Tek bir kısa cümleyle cevap ver. Bilmediğin bir şeyi uydurma." },
                    AIContextProviders = [memory]
                })
                .WithTelemetry();

            AgentSession session = await agent.CreateSessionAsync(cancellationToken);
            AgentResponse response = await agent.RunAsync(question, session, cancellationToken: cancellationToken);
            return response.Text;
        }
    }
}

public record StorageAndSearchScopeResponse(string SearchInAllSessionsOfUser, string SearchInThisSessionOnly);
