// MaxResults ile bir aramanın modele en çok kaç eski mesaj ekleyeceğini belirler ve eklenenleri gösterir.

using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.VectorData;
using Part2.AgentFramework.Api.Shared;

namespace Part2.AgentFramework.Api.Lessons.L2_41_LongTermMemory;

public static class MaxResults
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/max-results", AskAsync);
    }

    private async static Task<IResult> AskAsync(
        string userId, string question, int maxResults, [FromKeyedServices("memory")] VectorStore vectorStore,
        IChatClient chatClient, ILoggerFactory loggerFactory, CancellationToken cancellationToken)
    {
        if (maxResults < 1)
        {
            return Results.Problem("'maxResults' en az 1 olmalıdır.", statusCode: StatusCodes.Status400BadRequest);
        }

        using var memory = new ChatHistoryMemoryProvider(
            vectorStore,
            collectionName: "chat-history",
            vectorDimensions: 1536,
            _ => new ChatHistoryMemoryProvider.State(
                storageScope: new ChatHistoryMemoryProviderScope { UserId = userId, SessionId = Guid.NewGuid().ToString("N") },
                searchScope: new ChatHistoryMemoryProviderScope { UserId = userId }),
            // Varsayılan değer 3'tür. Soruya en yakın mesajlar seçilir.
            new ChatHistoryMemoryProviderOptions { MaxResults = maxResults },
            loggerFactory);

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

        // Provider'ın modele eklediği mesaj konuşma geçmişinde kalır. İlk iki satırı başlıktır, sonraki her satır bulunan bir mesajdır.
        string[] memories =
        [
            .. (agent.GetService<InMemoryChatHistoryProvider>()?.GetMessages(session) ?? [])
                .Where(item => item.GetAgentRequestMessageSourceType() == AgentRequestMessageSourceType.AIContextProvider)
                .SelectMany(item => item.Text.Split('\n').Skip(2))
        ];

        return Results.Ok(new MaxResultsResponse(memories, response.Text));
    }
}

public record MaxResultsResponse(string[] Memories, string Answer);
