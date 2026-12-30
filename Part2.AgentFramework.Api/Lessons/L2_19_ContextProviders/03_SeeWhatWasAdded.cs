// Bir provider'ın eklediği mesajların nasıl işaretlendiğini ve konuşma geçmişinde kaldığını gösterir.

using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using Part2.AgentFramework.Api.Shared;

namespace Part2.AgentFramework.Api.Lessons.L2_19_ContextProviders;

public static class SeeWhatWasAdded
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/see-what-was-added", RunTwiceAsync);
    }

    private async static Task<SeeWhatWasAddedResponse> RunTwiceAsync(string question, string nextQuestion, IChatClient chatClient, CancellationToken cancellationToken)
    {
        AIAgent agent = chatClient
            .AsAIAgent(new ChatClientAgentOptions
            {
                Name = "CanteenAssistant",
                ChatOptions = new ChatOptions { Instructions = "Yemekhane sorularını tek bir kısa cümleyle cevapla." },
                AIContextProviders = [new OpeningHoursProvider()]
            })
            .WithTelemetry();

        AgentSession session = await agent.CreateSessionAsync(cancellationToken);
        await agent.RunAsync(question, session, cancellationToken: cancellationToken);

        // Framework, modele giden her mesajın nereden geldiğini işaretler. "External", çağıranın gönderdiği mesajdır.
        SentMessage[] sentInFirstRun =
        [
            .. GetHistory(agent, session)
                .Where(message => message.Role == ChatRole.User)
                .Select(message => new SentMessage(message.GetAgentRequestMessageSourceType().Value, message.GetAgentRequestMessageSourceId(), message.Text))
        ];

        await agent.RunAsync(nextQuestion, session, cancellationToken: cancellationToken);

        return new SeeWhatWasAddedResponse(sentInFirstRun, [.. GetHistory(agent, session).Select(message => $"{message.Role}: {message.Text}")]);
    }

    private static List<ChatMessage> GetHistory(AIAgent agent, AgentSession session)
    {
        return agent.GetService<InMemoryChatHistoryProvider>()?.GetMessages(session) ?? [];
    }
}

internal sealed class OpeningHoursProvider : AIContextProvider
{
    protected override ValueTask<AIContext> ProvideAIContextAsync(InvokingContext context, CancellationToken cancellationToken = default)
    {
        return ValueTask.FromResult(new AIContext
        {
            // Talimat yalnızca bu çalıştırma içindir. Mesaj ise konuşmanın bir parçası olur.
            Instructions = "Saatleri 24 saat biçiminde yaz.",
            Messages = [new ChatMessage(ChatRole.User, "Bilgi: yemekhane 12:00 ile 14:30 arasında açık.")]
        });
    }
}

public record SeeWhatWasAddedResponse(SentMessage[] SentInFirstRun, string[] HistoryAfterSecondRun);

public record SentMessage(string Source, string? SourceId, string Text);
