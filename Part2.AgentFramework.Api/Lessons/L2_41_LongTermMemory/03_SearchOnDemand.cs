// Aramayı bir tool olarak verir: bellekte arayıp aramayacağına ve ne arayacağına model karar verir.

using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.VectorData;
using Part2.AgentFramework.Api.Shared;

namespace Part2.AgentFramework.Api.Lessons.L2_41_LongTermMemory;

public static class SearchOnDemand
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/search-on-demand", AskAsync);
    }

    private async static Task<SearchOnDemandResponse> AskAsync(
        string userId, string question, [FromKeyedServices("memory")] VectorStore vectorStore,
        IChatClient chatClient, ILoggerFactory loggerFactory, CancellationToken cancellationToken)
    {
        using var memory = new ChatHistoryMemoryProvider(
            vectorStore,
            collectionName: "chat-history",
            vectorDimensions: 1536,
            _ => new ChatHistoryMemoryProvider.State(
                storageScope: new ChatHistoryMemoryProviderScope { UserId = userId, SessionId = Guid.NewGuid().ToString("N") },
                searchScope: new ChatHistoryMemoryProviderScope { UserId = userId }),
            new ChatHistoryMemoryProviderOptions
            {
                // Varsayılan değer BeforeAIInvoke'tur: her çalıştırmadan önce provider kendisi arar.
                SearchTime = ChatHistoryMemoryProviderOptions.SearchBehavior.OnDemandFunctionCalling,
                FunctionToolName = "search_memories",
                FunctionToolDescription = "Kullanıcının önceki konuşmalarında arar. Kullanıcı kendisi ya da evcil hayvanları hakkında bir şey sorduğunda kullan.",
                // Tool çağrısı ve tool sonucu mesajlarının metni boştur. Boş metnin embedding'i üretilemez ve o çalıştırmanın hiçbir mesajı kaydedilmez.
                StorageInputResponseMessageFilter = messages => messages.Where(item => !string.IsNullOrWhiteSpace(item.Text))
            },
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

        // Modelin tool'a gönderdiği arama metinleri. Liste boşsa model hiç aramamıştır. "userQuestion", tool'un tek parametresinin adıdır.
        string?[] searches =
        [
            .. response.Messages
                .SelectMany(message => message.Contents.OfType<FunctionCallContent>())
                .Select(call => call.Arguments?["userQuestion"]?.ToString())
        ];

        return new SearchOnDemandResponse(searches, response.Text);
    }
}

public record SearchOnDemandResponse(string?[] Searches, string Answer);
