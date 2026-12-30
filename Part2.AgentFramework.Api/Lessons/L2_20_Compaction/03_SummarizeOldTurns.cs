// Eski mesajları modelin yazdığı bir özetle değiştirir ve yalnızca özet ile son mesajları gönderir.

using Microsoft.Agents.AI;
using Microsoft.Agents.AI.Compaction;
using Microsoft.Extensions.AI;
using Part2.AgentFramework.Api.Shared;

// Compaction deneyseldir; bu satır olmadan derleme MAAI001 hatasıyla durur.
#pragma warning disable MAAI001

namespace Part2.AgentFramework.Api.Lessons.L2_20_Compaction;

public static class SummarizeOldTurns
{
    private const string SummaryPrompt =
        """
        Tek görevin bu konuşmayı özetlemek. Konuşmaya cevap verme ve onu sürdürme.
        Önce kullanıcının verdiği her bilgiyi adları, tarihleri ve tutarları aynen koruyarak listele.
        Sonra önerileri konu başına tek kısa cümleyle yaz. Önceki özetteki bütün bilgileri koru.
        """;

    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapPost("/summarize-old-turns", RunAsync);
    }

    private async static Task<ConversationResult> RunAsync(string lastQuestion, IChatClient chatClient, CancellationToken cancellationToken)
    {
        // Özeti chatClient yazar. Altıdan fazla mesaj olunca son üçü kalır, daha eskilerin hepsi özetlenir.
        var strategy = new SummarizationCompactionStrategy(
            chatClient,
            trigger: CompactionTriggers.MessagesExceed(6),
            minimumPreservedGroups: 3,
            summarizationPrompt: SummaryPrompt,
            target: CompactionTriggers.Never);

        var recorder = new RecordingChatClient(chatClient);

        AIAgent agent = recorder
            .AsBuilder()
            .UseAIContextProviders(new CompactionProvider(strategy))
            .BuildAIAgent(TripConversation.Instructions, name: "TripPlanner")
            .WithTelemetry();

        return await TripConversation.RunAsync(agent, recorder, lastQuestion, cancellationToken);
    }
}
