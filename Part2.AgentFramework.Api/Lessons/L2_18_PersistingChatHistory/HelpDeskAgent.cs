// Geçmişini Redis'te tutan agent'ı oluşturur ve onu bir konuşma ID'siyle çalıştırır.

using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using Part2.AgentFramework.Api.Shared;

namespace Part2.AgentFramework.Api.Lessons.L2_18_PersistingChatHistory;

public class HelpDeskAgent(IChatClient chatClient, RedisChatHistoryProvider history)
{
    private readonly AIAgent _agent = chatClient
        .AsAIAgent(new ChatClientAgentOptions
        {
            Name = "HelpDesk",
            ChatOptions = new ChatOptions { Instructions = "Çalışanlara bilgisayar sorunlarında yardım et. En fazla iki kısa cümleyle cevap ver." },
            ChatHistoryProvider = history
        })
        .WithTelemetry();

    public async Task<ChatReply> SendAsync(Guid conversationId, string message, CancellationToken cancellationToken)
    {
        // Session her istekte yenidir ve yalnızca ID'yi taşır. Mesajları provider yükler.
        AgentSession session = await _agent.CreateSessionAsync(cancellationToken);
        RedisChatHistoryProvider.SetConversationId(session, conversationId);

        AgentResponse response = await _agent.RunAsync(message, session, cancellationToken: cancellationToken);

        return new ChatReply(conversationId, response.Text);
    }
}

public record ChatReply(Guid ConversationId, string Answer);
